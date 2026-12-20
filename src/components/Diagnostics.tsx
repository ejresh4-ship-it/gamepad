import { useEffect, useState } from 'react';
import { Card } from './ui';
import { CONSOLES } from '../lib/consoles';
import type { TFn } from '../lib/i18n';

interface Props {
  t: TFn;
  lang: 'fa' | 'en';
  pads: { id: string; buttons: boolean[] }[];
}

export function Diagnostics({ t, lang, pads }: Props) {
  const supported = typeof navigator !== 'undefined' && 'getGamepads' in navigator;
  const [vibMsg, setVibMsg] = useState<string | null>(null);

  const pad = pads[0];
  const raw = pad ? { id: pad.id, buttons: pad.buttons.length } : null;

  useEffect(() => {
    if (!vibMsg) return;
    const h = setTimeout(() => setVibMsg(null), 3500);
    return () => clearTimeout(h);
  }, [vibMsg]);

  const playVibration = async () => {
    const gps = navigator.getGamepads?.() ?? [];
    const gp = Array.from(gps).find((g) => g && (g as Gamepad & { vibrationActuator?: { playEffect: (type: string, opts: object) => Promise<string> } }).vibrationActuator);
    if (gp) {
      const actuator = (gp as Gamepad & { vibrationActuator?: { playEffect: (type: string, opts: object) => Promise<string> } }).vibrationActuator;
      try {
        await actuator!.playEffect('dual-rumble', {
          duration: 400,
          strongMagnitude: 1,
          weakMagnitude: 0.6,
        });
        setVibMsg('OK');
      } catch {
        setVibMsg('ERR');
      }
    } else {
      setVibMsg('NO');
    }
  };

  return (
    <div className="space-y-6">
      <header>
        <h1 className="text-2xl font-bold text-slate-100">{t('diagTitle')}</h1>
        <p className="mt-1 text-sm text-slate-400">{t('diagSub')}</p>
      </header>

      <div className="grid gap-6 lg:grid-cols-2">
        <Card title={t('diagTitle')}>
          <div className="space-y-3">
            <Row
              label={t('gamepadApi')}
              value={supported ? t('apiYes') : t('apiNo')}
              ok={supported}
            />
            <Row
              label={t('physicalPad')}
              value={pad ? pad.id.slice(0, 44) : t('noPad')}
              ok={!!pad}
            />
            <div className="pt-2">
              <button
                type="button"
                onClick={playVibration}
                disabled={!pad}
                className="rounded-xl border border-violet-500/60 bg-violet-500/10 px-5 py-2.5 text-sm font-bold text-violet-200 transition-all enabled:hover:bg-violet-500/25 disabled:opacity-40"
              >
                {t('vibPlay')}
              </button>
              {vibMsg === 'OK' && <p className="mt-2 text-xs text-emerald-300">{t('connected')}</p>}
              {vibMsg === 'NO' && <p className="mt-2 text-xs text-amber-300">{t('vibNo')}</p>}
              {vibMsg === 'ERR' && <p className="mt-2 text-xs text-rose-300">{t('vibNo')}</p>}
            </div>
          </div>
        </Card>

        <Card title={t('rawJson')}>
          {raw ? (
            <pre className="overflow-x-auto rounded-xl bg-slate-950/80 p-4 text-xs leading-relaxed text-sky-300">
              {JSON.stringify(raw, null, 2)}
            </pre>
          ) : (
            <p className="py-6 text-center text-sm text-slate-500">{t('noPad')}</p>
          )}
        </Card>
      </div>

      <Card title={t('supportMatrix')}>
        <div className="overflow-x-auto">
          <table className="w-full text-sm">
            <thead>
              <tr className="border-b border-slate-700 text-start text-xs uppercase text-slate-500">
                <th className="py-2 pe-4 text-start">{t('consoleCol')}</th>
                <th className="py-2 text-start">{t('statusCol')}</th>
              </tr>
            </thead>
            <tbody>
              {CONSOLES.map((c) => (
                <tr key={c.id} className="border-b border-slate-800/60 last:border-0">
                  <td className="py-2.5 pe-4 font-medium text-slate-200">
                    {lang === 'fa' ? c.nameFa : c.name}
                  </td>
                  <td className="py-2.5">
                    <span
                      className={`rounded-full px-2.5 py-0.5 text-xs font-bold ${
                        c.emulated ? 'bg-emerald-500/15 text-emerald-300' : 'bg-rose-500/15 text-rose-300'
                      }`}
                    >
                      {c.emulated ? t('compatFull') : t('compatLimited')}
                    </span>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </Card>

      <Card title={t('helpDriver')}>
        <p className="text-sm leading-relaxed text-slate-300">{t('helpDriverBody')}</p>
      </Card>
    </div>
  );
}

function Row({ label, value, ok }: { label: string; value: string; ok: boolean }) {
  return (
    <div className="flex items-center justify-between gap-4 rounded-xl border border-slate-700/60 bg-slate-800/40 px-4 py-3">
      <span className="text-sm text-slate-400">{label}</span>
      <span className="flex items-center gap-2 text-sm font-medium text-slate-200">
        <span className={`h-2.5 w-2.5 rounded-full ${ok ? 'bg-emerald-400' : 'bg-rose-400'}`} />
        {value}
      </span>
    </div>
  );
}
