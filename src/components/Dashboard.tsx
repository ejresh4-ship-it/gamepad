import { useEffect, useRef, useState } from 'react';
import { CONSOLES, getConsole } from '../lib/consoles';
import { Card, LiveStick } from './ui';
import type { ConsoleId, PadSnapshot } from '../lib/types';
import type { TFn } from '../lib/i18n';

interface Props {
  t: TFn;
  lang: 'fa' | 'en';
  selected: ConsoleId;
  onSelect: (id: ConsoleId) => void;
  pads: PadSnapshot[];
  emulating: boolean;
  onStart: () => void;
  onStop: () => void;
  notice: { kind: 'connect' | 'disconnect'; id: string } | null;
}

const PHYS_NAMES: Record<number, { fa: string; en: string }> = {
  0: { fa: 'دکمه ۱', en: 'Button 1' },
  1: { fa: 'دکمه ۲', en: 'Button 2' },
  2: { fa: 'دکمه ۳', en: 'Button 3' },
  3: { fa: 'دکمه ۴', en: 'Button 4' },
  4: { fa: 'شانه چپ', en: 'Left shoulder' },
  5: { fa: 'شانه راست', en: 'Right shoulder' },
  6: { fa: 'اهرم چپ', en: 'Left trigger' },
  7: { fa: 'اهرم راست', en: 'Right trigger' },
  8: { fa: 'انتخاب', en: 'Select/Back' },
  9: { fa: 'شروع', en: 'Start' },
  10: { fa: 'کلیک آنالوگ چپ', en: 'Left stick click' },
  11: { fa: 'کلیک آنالوگ راست', en: 'Right stick click' },
  12: { fa: 'جهت بالا', en: 'D-pad up' },
  13: { fa: 'جهت پایین', en: 'D-pad down' },
  14: { fa: 'جهت چپ', en: 'D-pad left' },
  15: { fa: 'جهت راست', en: 'D-pad right' },
  16: { fa: 'دکمه مرکزی', en: 'Home' },
  17: { fa: 'دکمه اضافه', en: 'Extra' },
};

export function Dashboard({
  t, lang, selected, onSelect, pads, emulating, onStart, onStop, notice,
}: Props) {
  const def = getConsole(selected);
  const pad = pads[0] ?? null;
  const axes = pad?.axes ?? [0, 0, 0, 0];

  return (
    <div className="space-y-6">
      {notice && (
        <div
          className={`rounded-xl border px-4 py-3 text-sm font-medium ${
            notice.kind === 'connect'
              ? 'border-emerald-500/50 bg-emerald-500/10 text-emerald-300'
              : 'border-amber-500/50 bg-amber-500/10 text-amber-300'
          }`}
        >
          {notice.kind === 'connect' ? t('notifConnect') : t('notifDisconnect')} — {notice.id}
        </div>
      )}

      <Card>
        <div className="flex flex-col items-center gap-8 md:flex-row md:items-stretch">
          <div
            className="flex w-full flex-col items-center justify-center rounded-2xl border p-6 md:w-1/2"
            style={{ borderColor: `${def.accent}44`, background: `radial-gradient(circle at 50% 40%, ${def.accent}14, transparent 70%)` }}
          >
            <div
              className="w-full max-w-sm [&>svg]:h-auto [&>svg]:w-full"
              dangerouslySetInnerHTML={{ __html: def.art }}
            />
            <p className="mt-2 text-xl font-bold text-slate-100">{lang === 'fa' ? def.nameFa : def.name}</p>
          </div>

          <div className="flex w-full flex-col justify-center gap-4 md:w-1/2">
            <StatusRow
              label={t('physicalPad')}
              value={pad ? pad.id.slice(0, 40) : t('noPad')}
              ok={!!pad}
            />
            <StatusRow
              label={t('virtualConsole')}
              value={lang === 'fa' ? def.nameFa : def.name}
              ok={true}
            />
            <StatusRow
              label={t('emuRunning')}
              value={emulating ? t('emuRunning') : t('emuIdle')}
              ok={emulating}
            />
            <div className="mt-2 flex gap-3">
              <button
                type="button"
                disabled={!pad || emulating}
                onClick={onStart}
                className="flex-1 rounded-xl bg-gradient-to-r from-violet-600 to-sky-600 px-6 py-3 font-bold text-white shadow-lg shadow-violet-900/40 transition-all enabled:hover:brightness-115 disabled:cursor-not-allowed disabled:opacity-40"
              >
                {t('startEmu')}
              </button>
              <button
                type="button"
                disabled={!emulating}
                onClick={onStop}
                className="flex-1 rounded-xl border border-rose-500/60 bg-rose-500/10 px-6 py-3 font-bold text-rose-300 transition-all enabled:hover:bg-rose-500/25 disabled:cursor-not-allowed disabled:opacity-40"
              >
                {t('stopEmu')}
              </button>
            </div>
            <p className="rounded-xl border border-amber-500/40 bg-amber-500/5 p-3 text-xs leading-relaxed text-amber-200/90">
              {t('emuWebTitle')}: {t('emuWebBody')}
            </p>
          </div>
        </div>
      </Card>

      <div className="grid gap-6 lg:grid-cols-3">
        <Card title={t('liveInput')} className="lg:col-span-2">
          {pad ? (
            <div className="space-y-5">
              <div className="flex flex-wrap gap-2">
                {pad.buttons.map((pressed, i) => (
                  <span
                    key={i}
                    className={`min-w-16 rounded-lg border px-3 py-1.5 text-center text-xs font-semibold transition-all duration-100 ${
                      pressed
                        ? 'border-violet-400 bg-violet-500/30 text-violet-100 shadow-[0_0_10px_rgba(139,92,246,0.6)]'
                        : 'border-slate-700 bg-slate-800/50 text-slate-500'
                    }`}
                  >
                    {PHYS_NAMES[i]?.[lang] ?? `B${i}`}
                  </span>
                ))}
              </div>
              <div className="flex flex-wrap gap-6">
                <LiveStick x={axes[0] ?? 0} y={axes[1] ?? 0} label={t('leftStick')} />
                <LiveStick x={axes[2] ?? 0} y={axes[3] ?? 0} label={t('rightStick')} />
                <div className="flex flex-col justify-center gap-3">
                  <TriggerBar value={pad.buttons[6] ? 1 : 0} label={PHYS_NAMES[6][lang]} />
                  <TriggerBar value={pad.buttons[7] ? 1 : 0} label={PHYS_NAMES[7][lang]} />
                </div>
              </div>
            </div>
          ) : (
            <div className="flex flex-col items-center gap-3 py-10 text-center">
              <p className="text-lg font-semibold text-slate-300">{t('noPad')}</p>
              <p className="max-w-sm text-sm text-slate-500">{t('noPadHint')}</p>
            </div>
          )}
        </Card>

        <Card title={t('compatDriver')}>
          <div className="space-y-3 text-sm">
            <p className="leading-relaxed text-slate-300">
              {lang === 'fa' ? def.protocolFa : def.protocol}
            </p>
            <p className="leading-relaxed text-slate-400">
              {lang === 'fa' ? def.notesFa : def.notes}
            </p>
            <span
              className={`inline-block rounded-full px-3 py-1 text-xs font-bold ${
                def.emulated
                  ? 'bg-emerald-500/15 text-emerald-300'
                  : 'bg-rose-500/15 text-rose-300'
              }`}
            >
              {def.emulated ? t('compatFull') : t('compatLimited')}
            </span>
          </div>
        </Card>
      </div>
    </div>
  );
}

function StatusRow({ label, value, ok }: { label: string; value: string; ok: boolean }) {
  return (
    <div className="flex items-center justify-between gap-4 rounded-xl border border-slate-700/60 bg-slate-800/40 px-4 py-3">
      <span className="text-sm text-slate-400">{label}</span>
      <span className="flex items-center gap-2 text-sm font-medium text-slate-200">
        <span className={`h-2.5 w-2.5 rounded-full ${ok ? 'bg-emerald-400 shadow-[0_0_8px_rgba(52,211,153,0.9)]' : 'bg-slate-600'}`} />
        {value}
      </span>
    </div>
  );
}

function TriggerBar({ value, label }: { value: number; label: string }) {
  return (
    <div className="w-40">
      <span className="mb-1 block text-xs text-slate-400">{label}</span>
      <div className="h-3 overflow-hidden rounded-full bg-slate-800">
        <div
          className="h-full rounded-full bg-gradient-to-r from-sky-500 to-violet-500 transition-all duration-100"
          style={{ width: `${value * 100}%` }}
        />
      </div>
    </div>
  );
}
