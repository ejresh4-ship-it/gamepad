import { useRef, useState } from 'react';
import { Card } from './ui';
import { getConsole } from '../lib/consoles';
import type { GameProfile, ConsoleId } from '../lib/types';
import type { TFn } from '../lib/i18n';

interface Props {
  t: TFn;
  lang: 'fa' | 'en';
  profiles: GameProfile[];
  currentMapping: unknown;
  currentConsole: ConsoleId;
  onSave: (name: string, game: string) => void;
  onLoad: (p: GameProfile) => void;
  onDelete: (id: string) => void;
  onExport: (p: GameProfile) => void;
  onExportAll: () => void;
  onImport: (file: File) => void;
}

export function Profiles({
  t, lang, profiles, currentMapping, currentConsole, onSave, onLoad, onDelete, onExport, onExportAll, onImport,
}: Props) {
  const [name, setName] = useState('');
  const [game, setGame] = useState('');
  const fileRef = useRef<HTMLInputElement>(null);

  const canSave = name.trim().length > 0;

  return (
    <div className="space-y-6">
      <header>
        <h1 className="text-2xl font-bold text-slate-100">{t('profTitle')}</h1>
        <p className="mt-1 text-sm text-slate-400">{t('profSub')}</p>
      </header>

      <Card>
        <div className="grid gap-4 md:grid-cols-[1fr_1fr_auto]">
          <label className="block">
            <span className="mb-1 block text-xs text-slate-400">{t('profName')}</span>
            <input
              value={name}
              onChange={(e) => setName(e.target.value)}
              className="w-full rounded-xl border border-slate-600 bg-slate-800/70 px-4 py-2.5 text-sm text-slate-100 outline-none transition-colors focus:border-violet-400"
              placeholder={t('profName')}
            />
          </label>
          <label className="block">
            <span className="mb-1 block text-xs text-slate-400">{t('gameName')}</span>
            <input
              value={game}
              onChange={(e) => setGame(e.target.value)}
              className="w-full rounded-xl border border-slate-600 bg-slate-800/70 px-4 py-2.5 text-sm text-slate-100 outline-none transition-colors focus:border-violet-400"
              placeholder={t('gameName')}
            />
          </label>
          <button
            type="button"
            disabled={!canSave}
            onClick={() => {
              onSave(name.trim(), game.trim());
              setName('');
              setGame('');
            }}
            className="self-end rounded-xl bg-gradient-to-r from-violet-600 to-sky-600 px-6 py-2.5 text-sm font-bold text-white transition-all enabled:hover:brightness-110 disabled:opacity-40"
          >
            {t('saveProfile')}
          </button>
        </div>
        <p className="mt-3 text-xs text-slate-500">
          {t('lastConsole')}: {lang === 'fa' ? getConsole(currentConsole).nameFa : getConsole(currentConsole).name}
        </p>
      </Card>

      <Card>
        <div className="flex items-center justify-between">
          <h2 className="text-sm font-semibold uppercase tracking-wider text-slate-400">
            {t('profTitle')}
          </h2>
          <div className="flex gap-2">
            <button
              type="button"
              onClick={onExportAll}
              disabled={profiles.length === 0}
              className="rounded-lg border border-slate-600 px-3 py-1.5 text-xs text-slate-300 transition-colors hover:border-violet-400 hover:text-violet-300 disabled:opacity-40"
            >
              {t('exportAll')}
            </button>
            <button
              type="button"
              onClick={() => fileRef.current?.click()}
              className="rounded-lg border border-slate-600 px-3 py-1.5 text-xs text-slate-300 transition-colors hover:border-sky-400 hover:text-sky-300"
            >
              {t('importFile')}
            </button>
          </div>
          <input
            ref={fileRef}
            type="file"
            accept="application/json"
            className="hidden"
            onChange={(e) => {
              const f = e.target.files?.[0];
              if (f) onImport(f);
              e.target.value = '';
            }}
          />
        </div>

        {profiles.length === 0 ? (
          <p className="py-8 text-center text-sm text-slate-500">{t('noProfiles')}</p>
        ) : (
          <ul className="mt-4 space-y-3">
            {profiles.map((p) => (
              <li
                key={p.id}
                className="flex flex-wrap items-center justify-between gap-3 rounded-xl border border-slate-700/60 bg-slate-800/40 px-4 py-3"
              >
                <div>
                  <p className="font-semibold text-slate-200">{p.name}</p>
                  <p className="text-xs text-slate-500">
                    {lang === 'fa' ? getConsole(p.virtual_console).nameFa : getConsole(p.virtual_console).name}
                    {p.game_name ? ` — ${p.game_name}` : ''}
                  </p>
                </div>
                <div className="flex gap-2">
                  <ActionBtn onClick={() => onLoad(p)} color="violet">{t('load')}</ActionBtn>
                  <ActionBtn onClick={() => onExport(p)} color="sky">{t('export')}</ActionBtn>
                  <ActionBtn onClick={() => onDelete(p.id)} color="rose">{t('del')}</ActionBtn>
                </div>
              </li>
            ))}
          </ul>
        )}
      </Card>
    </div>
  );
}

function ActionBtn({
  children, onClick, color,
}: {
  children: React.ReactNode;
  onClick: () => void;
  color: 'violet' | 'sky' | 'rose';
}) {
  const colors = {
    violet: 'border-violet-500/50 text-violet-300 hover:bg-violet-500/20',
    sky: 'border-sky-500/50 text-sky-300 hover:bg-sky-500/20',
    rose: 'border-rose-500/50 text-rose-300 hover:bg-rose-500/20',
  };
  return (
    <button
      type="button"
      onClick={onClick}
      className={`rounded-lg border px-3 py-1.5 text-xs font-medium transition-colors ${colors[color]}`}
    >
      {children}
    </button>
  );
}
