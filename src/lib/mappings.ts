import type { Mapping } from './types';

export const DEFAULT_MAPPING: Mapping = {
  buttons: {
    0: 'A',
    1: 'B',
    2: 'X',
    3: 'Y',
    4: 'LB',
    5: 'RB',
    6: 'LT',
    7: 'RT',
    8: 'BACK',
    9: 'START',
    10: 'LS',
    11: 'RS',
    12: 'UP',
    13: 'DOWN',
    14: 'LEFT',
    15: 'RIGHT',
  },
  sticks: {
    left: { deadZone: 0.08, sensitivity: 1, invertX: false, invertY: false },
    right: { deadZone: 0.08, sensitivity: 1, invertX: false, invertY: false },
  },
  triggerThreshold: 0.05,
};

export const cloneDefaultMapping = (): Mapping => JSON.parse(JSON.stringify(DEFAULT_MAPPING));

export function sanitizeMapping(raw: unknown): Mapping {
  const base = cloneDefaultMapping();
  if (!raw || typeof raw !== 'object') return base;
  const m = raw as Partial<Mapping>;
  if (m.buttons && typeof m.buttons === 'object') {
    for (const k of Object.keys(base.buttons)) {
      const v = (m.buttons as Record<string, string>)[k];
      if (typeof v === 'string') base.buttons[k] = v;
    }
  }
  if (m.sticks && typeof m.sticks === 'object') {
    for (const side of ['left', 'right'] as const) {
      const s = (m.sticks as Record<string, Partial<Mapping['sticks']['left']>>)[side];
      if (s && typeof s === 'object') {
        const target = base.sticks[side];
        if (typeof s.deadZone === 'number') target.deadZone = clamp01(s.deadZone);
        if (typeof s.sensitivity === 'number') target.sensitivity = clamp(s.sensitivity, 0.1, 3);
        if (typeof s.invertX === 'boolean') target.invertX = s.invertX;
        if (typeof s.invertY === 'boolean') target.invertY = s.invertY;
      }
    }
  }
  if (typeof m.triggerThreshold === 'number') {
    base.triggerThreshold = clamp01(m.triggerThreshold);
  }
  return base;
}

function clamp01(n: number) {
  return Math.min(1, Math.max(0, n));
}

function clamp(n: number, lo: number, hi: number) {
  return Math.min(hi, Math.max(lo, n));
}
