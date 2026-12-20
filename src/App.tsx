import { useCallback, useEffect, useState } from 'react';
import { makeT, type Lang } from './lib/i18n';
import { useGamepads } from './lib/useGamepads';
import { supabase } from './lib/supabase';
import { cloneDefaultMapping, sanitizeMapping } from './lib/mappings';
import { getConsole } from './lib/consoles';
import type { ConsoleId, GameProfile, Mapping } from './lib/types';
import { Dashboard } from './components/Dashboard';
import { ConsolePicker } from './components/ConsolePicker';
import { MappingEditor } from './components/MappingEditor';
import { Profiles } from './components/Profiles';
import { Diagnostics } from './components/Diagnostics';

type Tab = 'home' | 'pick' | 'map' | 'profiles' | 'diag';

const APP_ROW_ID = 'app';

export default function App() {
  const [lang, setLang] = useState<Lang>('fa');
  const t = makeT(lang);
  const rtl = lang === 'fa';

  const { pads, notice } = useGamepads();

  const [tab, setTab] = useState<Tab>('home');
  const [consoleId, setConsoleId] = useState<ConsoleId>('xbox360');
  const [mapping, setMapping] = useState<Mapping>(cloneDefaultMapping);
  const [emulating, setEmulating] = useState(false);
  const [profiles, setProfiles] = useState<GameProfile[]>([]);
  const [profilesError, setProfilesError] = useState<string | null>(null);

  // Load persisted state (settings + profiles) once.
  useEffect(() => {
    (async () => {
      const { data: settings } = await supabase
        .from('app_settings')
        .select('language, last_virtual_console')
        .eq('id', APP_ROW_ID)
        .maybeSingle();
      if (settings) {
        if (settings.language === 'en' || settings.language === 'fa') setLang(settings.language);
        if (settings.last_virtual_console) setConsoleId(settings.last_virtual_console as ConsoleId);
      }
      const { data: profs, error } = await supabase
        .from('game_profiles')
        .select('*')
        .order('updated_at', { ascending: false });
      if (!error && profs) {
        setProfiles(
          profs.map((p) => ({
            ...p,
            virtual_console: p.virtual_console as ConsoleId,
            mapping: sanitizeMapping(p.mapping),
          }))
        );
      } else if (error) {
        setProfilesError(error.message);
      }
    })();
  }, []);

  const persistSettings = useCallback(
    async (next: { language?: Lang; last_virtual_console?: ConsoleId }) => {
      const { data: existing } = await supabase
        .from('app_settings')
        .select('id')
        .eq('id', APP_ROW_ID)
        .maybeSingle();
      if (existing) {
        await supabase.from('app_settings').update(next).eq('id', APP_ROW_ID);
      } else {
        await supabase.from('app_settings').insert({ id: APP_ROW_ID, ...next });
      }
    },
    []
  );

  const changeLang = (l: Lang) => {
    setLang(l);
    persistSettings({ language: l });
  };

  const selectConsole = (id: ConsoleId) => {
    setConsoleId(id);
    persistSettings({ last_virtual_console: id });
  };

  const startEmulation = () => setEmulating(true);
  const stopEmulation = () => setEmulating(false);

  const saveProfile = async (name: string, game: string) => {
    setProfilesError(null);
    const { data, error } = await supabase
      .from('game_profiles')
      .insert({
        name,
        game_name: game || null,
        virtual_console: consoleId,
        mapping,
      })
      .select()
      .single();
    if (error) {
      setProfilesError(error.message);
      return;
    }
    setProfiles((prev) => [
      { ...data, mapping: sanitizeMapping(data.mapping) },
      ...prev,
    ]);
  };

  const loadProfile = (p: GameProfile) => {
    setConsoleId(p.virtual_console);
    setMapping(p.mapping);
    persistSettings({ last_virtual_console: p.virtual_console });
    setTab('home');
  };

  const deleteProfile = async (id: string) => {
    setProfilesError(null);
    const { error } = await supabase.from('game_profiles').delete().eq('id', id);
    if (error) {
      setProfilesError(error.message);
      return;
    }
    setProfiles((prev) => prev.filter((p) => p.id !== id));
  };

  const exportProfile = (p: GameProfile) => {
    const blob = new Blob([JSON.stringify(p, null, 2)], { type: 'application/json' });
    const url = URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url;
    a.download = `${p.name.replace(/[^\w-]+/g, '_')}.json`;
    a.click();
    URL.revokeObjectURL(url);
  };

  const exportAllProfiles = () => {
    const payload = profiles.map((p) => ({
      name: p.name,
      game_name: p.game_name,
      virtual_console: p.virtual_console,
      mapping: p.mapping,
    }));
    const blob = new Blob([JSON.stringify(payload, null, 2)], { type: 'application/json' });
    const url = URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url;
    a.download = 'gamepad-studio-profiles.json';
    a.click();
    URL.revokeObjectURL(url);
  };

  const importProfile = async (file: File) => {
    setProfilesError(null);
    try {
      const text = await file.text();
      const obj = JSON.parse(text) as {
        name?: string;
        game_name?: string | null;
        virtual_console?: string;
        mapping?: unknown;
      };
      if (!obj.name || typeof obj.name !== 'string') throw new Error('bad profile');
      const { data, error } = await supabase
        .from('game_profiles')
        .insert({
          name: obj.name,
          game_name: obj.game_name ?? null,
          virtual_console: (obj.virtual_console as ConsoleId) ?? 'xbox360',
          mapping: sanitizeMapping(obj.mapping),
        })
        .select()
        .single();
      if (error) throw error;
      setProfiles((prev) => [{ ...data, mapping: sanitizeMapping(data.mapping) }, ...prev]);
    } catch (e) {
      setProfilesError(e instanceof Error ? e.message : 'import failed');
    }
  };

  const tabs: { id: Tab; label: string }[] = [
    { id: 'home', label: t('navHome') },
    { id: 'pick', label: t('navPick') },
    { id: 'map', label: t('navMap') },
    { id: 'profiles', label: t('navProfiles') },
    { id: 'diag', label: t('navDiag') },
  ];

  return (
    <div dir={rtl ? 'rtl' : 'ltr'} className="min-h-screen bg-[#070b14] text-slate-200">
      <div className="pointer-events-none fixed inset-0 bg-[radial-gradient(ellipse_at_top,rgba(76,29,149,0.18),transparent_60%),radial-gradient(ellipse_at_bottom_right,rgba(14,165,233,0.10),transparent_55%)]" />

      <header className="sticky top-0 z-20 border-b border-slate-800/80 bg-[#070b14]/85 backdrop-blur">
        <div className="mx-auto flex max-w-6xl flex-wrap items-center gap-4 px-4 py-3">
          <div className="flex items-center gap-2">
            <GamepadLogo />
            <div>
              <h1 className="text-lg font-black leading-tight text-slate-100">{t('appName')}</h1>
              <p className="text-xs text-slate-500">{t('tagline')}</p>
            </div>
          </div>

          <nav className="order-3 flex w-full flex-wrap gap-1 md:order-2 md:w-auto md:flex-1 md:justify-center">
            {tabs.map((tb) => (
              <button
                key={tb.id}
                type="button"
                onClick={() => setTab(tb.id)}
                className={`rounded-lg px-3.5 py-2 text-sm font-medium transition-all duration-200 ${
                  tab === tb.id
                    ? 'bg-violet-500/20 text-violet-200 shadow-[inset_0_-2px_0_rgba(167,139,250,0.9)]'
                    : 'text-slate-400 hover:bg-slate-800/60 hover:text-slate-200'
                }`}
              >
                {tb.label}
              </button>
            ))}
          </nav>

          <div className="order-2 ms-auto flex items-center gap-2 md:order-3">
            <span
              className={`flex items-center gap-1.5 rounded-full px-3 py-1 text-xs font-bold ${
                pads.length
                  ? 'bg-emerald-500/15 text-emerald-300'
                  : 'bg-slate-700/40 text-slate-400'
              }`}
            >
              <span className={`h-2 w-2 rounded-full ${pads.length ? 'animate-pulse bg-emerald-400' : 'bg-slate-500'}`} />
              {pads.length ? t('connected') : t('disconnected')}
            </span>
            <button
              type="button"
              onClick={() => changeLang(lang === 'fa' ? 'en' : 'fa')}
              className="rounded-lg border border-slate-700 px-3 py-1.5 text-xs font-bold text-slate-300 transition-colors hover:border-sky-400 hover:text-sky-300"
            >
              {lang === 'fa' ? 'EN' : 'فا'}
            </button>
          </div>
        </div>
      </header>

      <main className="relative mx-auto max-w-6xl px-4 py-8">
        {tab === 'home' && (
          <Dashboard
            t={t}
            lang={lang}
            selected={consoleId}
            onSelect={selectConsole}
            pads={pads}
            emulating={emulating}
            onStart={startEmulation}
            onStop={stopEmulation}
            notice={notice}
          />
        )}
        {tab === 'pick' && (
          <ConsolePicker
            t={t}
            lang={lang}
            selected={consoleId}
            onSelect={selectConsole}
            onConfigure={(id) => {
              selectConsole(id);
              setTab('map');
            }}
          />
        )}
        {tab === 'map' && (
          <MappingEditor
            t={t}
            consoleId={consoleId}
            mapping={mapping}
            onChange={setMapping}
            pads={pads}
          />
        )}
        {tab === 'profiles' && (
          <Profiles
            t={t}
            lang={lang}
            profiles={profiles}
            currentConsole={consoleId}
            currentMapping={mapping}
            onSave={saveProfile}
            onLoad={loadProfile}
            onDelete={deleteProfile}
            onExport={exportProfile}
            onExportAll={exportAllProfiles}
            onImport={importProfile}
          />
        )}
        {tab === 'diag' && <Diagnostics t={t} lang={lang} pads={pads} />}

        {profilesError && (
          <p className="mt-4 rounded-xl border border-rose-500/50 bg-rose-500/10 px-4 py-3 text-sm text-rose-300">
            {profilesError}
          </p>
        )}
      </main>

      <footer className="relative mx-auto max-w-6xl px-4 pb-10 pt-2 text-center text-xs text-slate-600">
        GamePad Studio — {getConsole(consoleId).name}
      </footer>
    </div>
  );
}

function GamepadLogo() {
  return (
    <div className="flex h-10 w-10 items-center justify-center rounded-xl bg-gradient-to-br from-violet-600 to-sky-500 shadow-lg shadow-violet-900/40">
      <svg viewBox="0 0 24 24" className="h-6 w-6 text-white" fill="none" stroke="currentColor" strokeWidth="2">
        <path d="M6 12h4m-2-2v4m7-1h.01M17 11h.01M7 7h10a5 5 0 0 1 5 5v3a3 3 0 0 1-5.4 1.8L15 15H9l-1.6 1.8A3 3 0 0 1 2 15v-3a5 5 0 0 1 5-5Z" strokeLinecap="round" strokeLinejoin="round" />
      </svg>
    </div>
  );
}
