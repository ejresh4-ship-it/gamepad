import type { ConsoleDef, ConsoleId } from './types';

function xboxSvg(accent: string) {
  return `<svg viewBox="0 0 240 160" xmlns="http://www.w3.org/2000/svg">
  <ellipse cx="120" cy="90" rx="95" ry="60" fill="#101a2e" stroke="${accent}" stroke-width="3"/>
  <circle cx="120" cy="80" r="17" fill="#0a0f1c" stroke="${accent}" stroke-width="2.5"/>
  <path d="M110 70 L120 80 L130 70 M120 80 L120 92" stroke="${accent}" stroke-width="2.5" fill="none"/>
  <circle cx="70" cy="72" r="15" fill="#0a0f1c" stroke="#475569" stroke-width="2"/>
  <circle cx="170" cy="72" r="15" fill="#0a0f1c" stroke="#475569" stroke-width="2"/>
  <circle cx="95" cy="103" r="11" fill="#0a0f1c" stroke="#475569" stroke-width="2"/>
  <circle cx="145" cy="103" r="11" fill="#0a0f1c" stroke="#475569" stroke-width="2"/>
  <circle cx="60" cy="55" r="8" fill="#1e293b" stroke="${accent}" stroke-width="1.5"/>
  <circle cx="180" cy="55" r="8" fill="#1e293b" stroke="${accent}" stroke-width="1.5"/>
  <rect x="97" y="118" width="12" height="6" rx="3" fill="#1e293b"/>
  <rect x="131" y="118" width="12" height="6" rx="3" fill="#1e293b"/>
</svg>`;
}

function playstationSvg(accent: string, glyph: 'ps' | 'du') {
  const logo = glyph === 'ps'
    ? `<text x="120" y="86" text-anchor="middle" font-size="15" font-weight="700" fill="${accent}">PS</text>`
    : `<text x="120" y="86" text-anchor="middle" font-size="13" font-weight="700" fill="${accent}">◐</text>`;
  return `<svg viewBox="0 0 240 160" xmlns="http://www.w3.org/2000/svg">
  <ellipse cx="120" cy="90" rx="95" ry="60" fill="#0d1322" stroke="${accent}" stroke-width="3"/>
  <rect x="102" y="62" width="36" height="36" rx="6" fill="#0a0f1c" stroke="${accent}" stroke-width="2.5"/>
  ${logo}
  <circle cx="72" cy="70" r="12" fill="#0a0f1c" stroke="#64748b" stroke-width="2"/>
  <circle cx="168" cy="70" r="12" fill="#0a0f1c" stroke="#64748b" stroke-width="2"/>
  <circle cx="92" cy="100" r="10" fill="#0a0f1c" stroke="#64748b" stroke-width="2"/>
  <circle cx="148" cy="100" r="10" fill="#0a0f1c" stroke="#64748b" stroke-width="2"/>
  <rect x="52" y="50" width="14" height="9" rx="4" fill="#1e293b" stroke="${accent}" stroke-width="1"/>
  <rect x="174" y="50" width="14" height="9" rx="4" fill="#1e293b" stroke="${accent}" stroke-width="1"/>
  <path d="M105 115 L120 108 L135 115" stroke="#64748b" stroke-width="2" fill="none"/>
</svg>`;
}

function switchSvg() {
  return `<svg viewBox="0 0 240 160" xmlns="http://www.w3.org/2000/svg">
  <rect x="30" y="30" width="20" height="100" rx="10" fill="#101a2e" stroke="#e2000f" stroke-width="2.5"/>
  <rect x="190" y="30" width="20" height="100" rx="10" fill="#101a2e" stroke="#00b7c3" stroke-width="2.5"/>
  <rect x="52" y="38" width="136" height="84" rx="6" fill="#0a0f1c" stroke="#334155" stroke-width="2"/>
  <circle cx="40" cy="60" r="9" fill="#0a0f1c" stroke="#475569" stroke-width="2"/>
  <circle cx="200" cy="90" r="9" fill="#0a0f1c" stroke="#475569" stroke-width="2"/>
  <circle cx="40" cy="95" r="7" fill="#1e293b"/>
  <circle cx="200" cy="55" r="7" fill="#1e293b"/>
  <circle cx="100" cy="80" r="14" fill="#0a0f1c" stroke="#475569" stroke-width="2"/>
  <circle cx="140" cy="80" r="14" fill="#0a0f1c" stroke="#475569" stroke-width="2"/>
</svg>`;
}

function genericSvg() {
  return `<svg viewBox="0 0 240 160" xmlns="http://www.w3.org/2000/svg">
  <rect x="35" y="50" width="170" height="65" rx="30" fill="#101a2e" stroke="#38bdf8" stroke-width="3"/>
  <circle cx="75" cy="82" r="14" fill="#0a0f1c" stroke="#475569" stroke-width="2"/>
  <circle cx="165" cy="82" r="14" fill="#0a0f1c" stroke="#475569" stroke-width="2"/>
  <circle cx="120" cy="70" r="9" fill="#0a0f1c" stroke="#475569" stroke-width="2"/>
  <circle cx="120" cy="96" r="9" fill="#0a0f1c" stroke="#475569" stroke-width="2"/>
  <rect x="98" y="56" width="10" height="6" rx="3" fill="#1e293b"/>
  <rect x="132" y="56" width="10" height="6" rx="3" fill="#1e293b"/>
</svg>`;
}

const ds4Labels: Record<string, string> = {
  '0': '✕', '1': '◯', '2': '□', '3': '△', '4': 'L1', '5': 'R1',
  '6': 'L2', '7': 'R2', '8': 'SHARE', '9': 'OPTIONS', '10': 'L3', '11': 'R3',
  '12': 'UP', '13': 'DOWN', '14': 'LEFT', '15': 'RIGHT', '16': 'PS', '17': 'TOUCH',
};

const dualsenseLabels: Record<string, string> = {
  ...ds4Labels,
  '8': 'SHARE', '9': 'OPTIONS', '16': 'PS', '17': 'MUTE',
};

const switchLabels: Record<string, string> = {
  '0': 'B', '1': 'A', '2': 'Y', '3': 'X', '4': 'L', '5': 'R',
  '6': 'ZL', '7': 'ZR', '8': '−', '9': '+', '10': 'LS', '11': 'RS',
  '12': 'UP', '13': 'DOWN', '14': 'LEFT', '15': 'RIGHT', '16': 'HOME', '17': 'CAPTURE',
};

const xboxLabels: Record<string, string> = {
  '0': 'A', '1': 'B', '2': 'X', '3': 'Y', '4': 'LB', '5': 'RB',
  '6': 'LT', '7': 'RT', '8': 'VIEW', '9': 'MENU', '10': 'LS', '11': 'RS',
  '12': 'UP', '13': 'DOWN', '14': 'LEFT', '15': 'RIGHT', '16': 'XBOX', '17': 'PILOT',
};

const diLabels: Record<string, string> = {
  '0': 'B1', '1': 'B2', '2': 'B3', '3': 'B4', '4': 'B5', '5': 'B6',
  '6': 'B7', '7': 'B8', '8': 'B9', '9': 'B10', '10': 'B11', '11': 'B12',
  '12': 'UP', '13': 'DOWN', '14': 'LEFT', '15': 'RIGHT',
};

export const CONSOLES: ConsoleDef[] = [
  {
    id: 'xbox360',
    name: 'Xbox 360',
    nameFa: 'ایکس‌باکس ۳۶۰',
    release: '2005',
    art: xboxSvg('#22c55e'),
    emulated: true,
    protocol: 'XInput — mature emulation path via ViGEmBus (XBOX 360 class)',
    protocolFa: 'پروتکل XInput — مسیر شبیه‌سازی بالغ از طریق درایور ViGEmBus',
    driver: 'ViGEmBus (XBOX 360 class)',
    driverFa: 'درایور ViGEmBus (کلاس دسته ۳۶۰)',
    notes: 'Widest game compatibility on Windows. The native build targets this first.',
    notesFa: 'بیشترین سازگاری با بازی‌های ویندوز. برنامه بومی ابتدا همین هدف را پیاده می‌کند.',
    buttonLabels: xboxLabels,
    accent: '#22c55e',
  },
  {
    id: 'xboxone',
    name: 'Xbox One',
    nameFa: 'ایکس‌باکس وان',
    release: '2013',
    art: xboxSvg('#3b82f6'),
    emulated: true,
    protocol: 'XInput-compatible via ViGEmBus Xbox 360 class (One GIP protocol not public)',
    protocolFa: 'سازگار با XInput از طریق درایور ViGEmBus (پروتکل GIP عمومی نیست)',
    driver: 'ViGEmBus (XBOX 360 class, presented as One preset)',
    driverFa: 'درایور ViGEmBus (کلاس ۳۶۰ با پریست وان)',
    notes: 'Games treat it as an Xbox pad; the wire protocol differs but games never see that.',
    notesFa: 'بازی‌ها آن را دسته اکس‌باکس می‌بینند؛ پروتکل سیمی متفاوت است اما بازی هرگز آن را نمی‌بیند.',
    buttonLabels: xboxLabels,
    accent: '#3b82f6',
  },
  {
    id: 'xboxseries',
    name: 'Xbox Series X|S',
    nameFa: 'ایکس‌باکس سری X و S',
    release: '2020',
    art: xboxSvg('#0ea5e9'),
    emulated: true,
    protocol: 'XInput-compatible via ViGEmBus Xbox 360 class',
    protocolFa: 'سازگار با XInput از طریق درایور ViGEmBus',
    driver: 'ViGEmBus (XBOX 360 class, Series preset)',
    driverFa: 'درایور ViGEmBus (کلاس ۳۶۰ با پریست سری)',
    notes: 'Same emulation path as Xbox One. Share-button label shown as PILOT.',
    notesFa: 'همان مسیر شبیه‌سازی ایکس‌باکس وان. دکمه اشتراک با برچسب PILOT نمایش داده می‌شود.',
    buttonLabels: xboxLabels,
    accent: '#0ea5e9',
  },
  {
    id: 'ps3',
    name: 'PlayStation 3',
    nameFa: 'پلی‌استیشن ۳',
    release: '2006',
    art: playstationSvg('#64748b', 'ps'),
    emulated: false,
    protocol: 'DirectInput — DualShock 3 USB protocol not emulated',
    protocolFa: 'DirectInput — پروتکل یو‌اس‌بی DualShock 3 شبیه‌سازی نشده',
    driver: 'None shipped',
    driverFa: 'درایوری همراه نیست',
    notes: 'NOT emulated. Reaches games only as a generic DirectInput pad.',
    notesFa: 'شبیه‌سازی نمی‌شود. فقط به شکل دسته عمومی DirectInput دیده می‌شود.',
    buttonLabels: ds4Labels,
    accent: '#64748b',
  },
  {
    id: 'ps4',
    name: 'PlayStation 4',
    nameFa: 'پلی‌استیشن ۴',
    release: '2013',
    art: playstationSvg('#3b82f6', 'ps'),
    emulated: false,
    protocol: 'DualShock 4 HID — experimental, not implemented in this build',
    protocolFa: 'HID نوع DualShock 4 — آزمایشی و در این نسخه پیاده‌سازی نشده',
    driver: 'None shipped',
    driverFa: 'درایوری همراه نیست',
    notes: 'NOT emulated. Mapping UI works; games will not see a DualShock.',
    notesFa: 'شبیه‌سازی نمی‌شود. رابط نقشه کار می‌کند اما بازی، دسته DualShock نمی‌بیند.',
    buttonLabels: ds4Labels,
    accent: '#3b82f6',
  },
  {
    id: 'ps5',
    name: 'PlayStation 5',
    nameFa: 'پلی‌استیشن ۵',
    release: '2020',
    art: playstationSvg('#e2e8f0', 'du'),
    emulated: false,
    protocol: 'DualSense HID — experimental, not implemented in this build',
    protocolFa: 'HID نوع DualSense — آزمایشی و در این نسخه پیاده‌سازی نشده',
    driver: 'None shipped',
    driverFa: 'درایوری همراه نیست',
    notes: 'NOT emulated. Some Steam games accept Xbox-class pads instead.',
    notesFa: 'شبیه‌سازی نمی‌شود. بسیاری از بازی‌های استیم دسته کلاس اکس‌باکس را می‌پذیرند.',
    buttonLabels: dualsenseLabels,
    accent: '#e2e8f0',
  },
  {
    id: 'switchpro',
    name: 'Nintendo Switch Pro',
    nameFa: 'نینتندو سوییچ پرو',
    release: '2017',
    art: switchSvg(),
    emulated: false,
    protocol: 'Switch HID protocol — not implemented in this build',
    protocolFa: 'پروتکل HID سوییچ — در این نسخه پیاده‌سازی نشده',
    driver: 'None shipped',
    driverFa: 'درایوری همراه نیست',
    notes: 'NOT emulated. Steam treats physical Pro pads separately.',
    notesFa: 'شبیه‌سازی نمی‌شود. استیم دسته فیزیکی سوییچ را جداگانه مدیریت می‌کند.',
    buttonLabels: switchLabels,
    accent: '#e2000f',
  },
  {
    id: 'directinput',
    name: 'Generic DirectInput',
    nameFa: 'دسته عمومی DirectInput',
    release: '—',
    art: genericSvg(),
    emulated: true,
    protocol: 'DirectInput — vJoy-style virtual stick path',
    protocolFa: 'DirectInput — مسیر دسته مجازی به سبک vJoy',
    driver: 'vJoy-class driver (native build)',
    driverFa: 'درایور کلاس vJoy (نسخه بومی)',
    notes: 'For older PC games that refuse XInput pads.',
    notesFa: 'برای بازی‌های قدیمی رایانه که دسته XInput را نمی‌پذیرند.',
    buttonLabels: diLabels,
    accent: '#38bdf8',
  },
];

export const getConsole = (id: ConsoleId): ConsoleDef =>
  CONSOLES.find((c) => c.id === id) ?? CONSOLES[0];
