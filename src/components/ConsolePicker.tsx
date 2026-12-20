import { CONSOLES } from '../lib/consoles';
import type { ConsoleId } from '../lib/types';
import type { TFn } from '../lib/i18n';

interface Props {
  t: TFn;
  lang: 'fa' | 'en';
  selected: ConsoleId;
  onSelect: (id: ConsoleId) => void;
  onConfigure: (id: ConsoleId) => void;
}

export function ConsolePicker({ t, lang, selected, onSelect, onConfigure }: Props) {
  return (
    <div>
      <header className="mb-6">
        <h1 className="text-2xl font-bold text-slate-100">{t('pickTitle')}</h1>
        <p className="mt-1 text-sm text-slate-400">{t('pickSub')}</p>
      </header>

      <div className="grid gap-5 sm:grid-cols-2 xl:grid-cols-3">
        {CONSOLES.map((c) => {
          const isSel = c.id === selected;
          return (
            <article
              key={c.id}
              className={`group flex flex-col rounded-2xl border p-5 transition-all duration-300 hover:-translate-y-1 ${
                isSel
                  ? 'border-violet-400/80 bg-slate-800/70 shadow-[0_0_24px_rgba(139,92,246,0.25)]'
                  : 'border-slate-700/60 bg-slate-900/60 hover:border-slate-500'
              }`}
            >
              <div
                className="mb-4 rounded-xl p-4 [&>svg]:h-auto [&>svg]:w-full"
                style={{ background: `radial-gradient(circle at 50% 50%, ${c.accent}12, transparent 75%)` }}
                dangerouslySetInnerHTML={{ __html: c.art }}
              />
              <h3 className="text-lg font-bold text-slate-100">{lang === 'fa' ? c.nameFa : c.name}</h3>
              <p className="mt-1 text-xs text-slate-500">{c.release}</p>

              <span
                className={`mt-3 inline-flex w-fit items-center gap-1.5 rounded-full px-3 py-1 text-xs font-bold ${
                  c.emulated
                    ? 'bg-emerald-500/15 text-emerald-300'
                    : 'bg-amber-500/15 text-amber-300'
                }`}
              >
                <span className={`h-1.5 w-1.5 rounded-full ${c.emulated ? 'bg-emerald-400' : 'bg-amber-400'}`} />
                {c.emulated ? t('compatFull') : t('compatDriver')}
              </span>

              <p className="mt-3 flex-1 text-xs leading-relaxed text-slate-400">
                {lang === 'fa' ? c.notesFa : c.notes}
              </p>

              <div className="mt-4 flex gap-2">
                <button
                  type="button"
                  onClick={() => onSelect(c.id)}
                  disabled={isSel}
                  className={`flex-1 rounded-xl px-4 py-2 text-sm font-bold transition-all ${
                    isSel
                      ? 'cursor-default border border-emerald-500/50 bg-emerald-500/15 text-emerald-300'
                      : 'bg-gradient-to-r from-violet-600 to-sky-600 text-white hover:brightness-110'
                  }`}
                >
                  {isSel ? t('selected') : t('select')}
                </button>
                <button
                  type="button"
                  onClick={() => onConfigure(c.id)}
                  className="rounded-xl border border-slate-600 px-4 py-2 text-sm font-medium text-slate-300 transition-colors hover:border-violet-400 hover:text-violet-300"
                >
                  {t('config')}
                </button>
              </div>
            </article>
          );
        })}
      </div>
    </div>
  );
}
