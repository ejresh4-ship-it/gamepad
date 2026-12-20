import { useEffect, useState } from 'react';
import { Card, LiveStick, Slider } from './ui';
import { getConsole } from '../lib/consoles';
import type { ConsoleId, Mapping, PadSnapshot } from '../lib/types';
import type { Key, TFn } from '../lib/i18n';

interface Props {
  t: TFn;
  consoleId: ConsoleId;
  mapping: Mapping;
  onChange: (m: Mapping) => void;
  pads: PadSnapshot[];
}

const BUTTON_KEYS = Array.from({ length: 17 }, (_, i) => String(i));
const TARGET_OPTIONS = [
  'A', 'B', 'X', 'Y', 'LB', 'RB', 'LT', 'RT', 'BACK', 'START', 'LS', 'RS',
  'UP', 'DOWN', 'LEFT', 'RIGHT', 'HOME', 'TOUCH', 'MUTE', 'CAPTURE', 'NONE',
];

export function MappingEditor({ t, consoleId, mapping, onChange, pads }: Props) {
  const def = getConsole(consoleId);
  const labels = def.buttonLabels;
  const pad = pads[0] ?? null;

  const [capturing, setCapturing] = useState<string | null>(null);

  useEffect(() => {
    if (!capturing || !pad) return;
    for (let i = 0; i < pad.buttons.length; i++) {
      if (pad.buttons[i]) {
        const key = capturing;
        onChange({
          ...mapping,
          buttons: { ...mapping.buttons, [key]: String(i) },
        });
        setCapturing(null);
        return;
      }
    }
  }, [pad, capturing, mapping, onChange]);

  const setStick = (side: 'left' | 'right', patch: Partial<Mapping['sticks']['left']>) => {
    onChange({
      ...mapping,
      sticks: { ...mapping.sticks, [side]: { ...mapping.sticks[side], ...patch } },
    });
  };

  const physicalLabel = (key: string) => {
    const n = Number(key);
    if (n >= 12 && n <= 15) return `${t('dpad')} ${labels[key] ?? key}`;
    if (n <= 11) return `${t('physBtn')} ${n + 1}`;
    return `${t('physBtn')} ${n + 1}`;
  };

  const axes = pad?.axes ?? [];
  const lx = axes[0] ?? 0;
  const ly = axes[1] ?? 0;
  const rx = axes[2] ?? 0;
  const ry = axes[3] ?? 0;

  return (
    <div className="space-y-6">
      <Card>
        <div className="mb-4 flex flex-wrap items-center justify-between gap-3">
          <div>
            <h2 className="text-lg font-bold text-slate-100">{t('mapTitle')}</h2>
            <p className="text-sm text-slate-400">{t('mapSub')}</p>
          </div>
          <button
            type="button"
            onClick={() => onChange({ ...mapping, buttons: { ...defaultButtons } })}
            className="rounded-xl border border-slate-600 px-4 py-2 text-sm text-slate-300 transition-colors hover:border-violet-400 hover:text-violet-300"
          >
            {t('resetMap')}
          </button>
        </div>

        <div className="grid gap-2 sm:grid-cols-2">
          {BUTTON_KEYS.map((key) => {
            const bound = mapping.buttons[key] ?? '';
            const isDpad = Number(key) >= 12 && Number(key) <= 15;
            return (
              <div
                key={key}
                className="flex items-center justify-between gap-3 rounded-xl border border-slate-700/60 bg-slate-800/40 px-4 py-2.5"
              >
                <span className={`text-sm ${isDpad ? 'text-sky-300' : 'text-slate-300'}`}>
                  {isDpad ? `${t('dpad')} ${labels[key] ?? ''}` : `${t('physBtn')} ${Number(key) + 1}`}
                </span>
                {capturing === key ? (
                  <span className="animate-pulse text-sm font-medium text-violet-300">
                    {t('pressHint')}
                  </span>
                ) : (
                  <button
                    type="button"
                    onClick={() => setCapturing(key)}
                    className="min-w-24 rounded-lg border border-violet-500/50 bg-violet-500/10 px-3 py-1 text-sm font-semibold text-violet-200 transition-all hover:bg-violet-500/25"
                  >
                    {(labels[bound] ?? bound) || t('removeMap')}
                  </button>
                )}
              </div>
            );
          })}
        </div>
        {capturing && (
          <p className="mt-3 text-center text-sm text-slate-400">{t('pressHint')}</p>
        )}
      </Card>

      <div className="grid gap-6 lg:grid-cols-2">
        {(['left', 'right'] as const).map((side) => {
          const cfg = mapping.sticks[side];
          const active = pad !== null;
          return (
            <Card key={side} title={side === 'left' ? t('leftStick') : t('rightStick')}>
              <div className="flex flex-wrap items-start gap-6">
                {active && (
                  <LiveStick
                    x={side === 'left' ? lx : rx}
                    y={side === 'left' ? ly : ry}
                    label=""
                  />
                )}
                <div className="flex-1 space-y-4">
                  <Slider
                    label={t('deadZone')}
                    min={0}
                    max={0.5}
                    step={0.01}
                    value={cfg.deadZone}
                    onChange={(v) => setStick(side, { deadZone: v })}
                    format={(v) => `${Math.round(v * 100)}%`}
                  />
                  <Slider
                    label={t('sensitivity')}
                    min={0.2}
                    max={2}
                    step={0.05}
                    value={cfg.sensitivity}
                    onChange={(v) => setStick(side, { sensitivity: v })}
                    format={(v) => `${v.toFixed(2)}x`}
                  />
                  <div className="flex gap-2">
                    <ToggleMini
                      on={cfg.invertX}
                      label={t('invertX')}
                      onClick={() => setStick(side, { invertX: !cfg.invertX })}
                    />
                    <ToggleMini
                      on={cfg.invertY}
                      label={t('invertY')}
                      onClick={() => setStick(side, { invertY: !cfg.invertY })}
                    />
                  </div>
                </div>
              </div>
            </Card>
          );
        })}
      </div>

      <Card title={t('triggers')}>
        <Slider
          label={t('triggerTh')}
          min={0}
          max={0.5}
          step={0.01}
          value={mapping.triggerThreshold}
          onChange={(v) => onChange({ ...mapping, triggerThreshold: v })}
          format={(v) => `${Math.round(v * 100)}%`}
        />
      </Card>
    </div>
  );
}

function ToggleMini({ on, label, onClick }: { on: boolean; label: string; onClick: () => void }) {
  return (
    <button
      type="button"
      onClick={onClick}
      className={`flex-1 rounded-lg border px-3 py-1.5 text-xs font-medium transition-all ${
        on
          ? 'border-sky-400/60 bg-sky-500/20 text-sky-200'
          : 'border-slate-700 bg-slate-800/60 text-slate-400 hover:border-slate-500'
      }`}
    >
      {label}
    </button>
  );
}

const defaultButtons: Record<string, string> = Object.fromEntries(
  BUTTON_KEYS.map((k) => [k, ''])
);

export { TARGET_OPTIONS };
