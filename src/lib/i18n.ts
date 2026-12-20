export type Lang = 'fa' | 'en';

const dict = {
  appName: { fa: 'گیم‌پد استودیو', en: 'GamePad Studio' },
  tagline: {
    fa: 'شبیه‌ساز یونیورسال دسته بازی',
    en: 'Universal game controller emulator',
  },
  navHome: { fa: 'میزکار', en: 'Dashboard' },
  navPick: { fa: 'انتخاب کنسول', en: 'Pick Console' },
  navMap: { fa: 'نقشه دکمه‌ها', en: 'Mapping' },
  navProfiles: { fa: 'پروفایل‌های بازی', en: 'Game Profiles' },
  navDiag: { fa: 'عیب‌یابی', en: 'Diagnostics' },
  navHelp: { fa: 'راهنما', en: 'Help' },

  physicalPad: { fa: 'دسته فیزیکی', en: 'Physical controller' },
  noPad: { fa: 'دسته‌ای وصل نیست', en: 'No controller connected' },
  noPadHint: {
    fa: 'دسته را با کابل USB وصل کنید و یک دکمه را فشار دهید تا مرورگر آن را ببیند.',
    en: 'Plug the controller in over USB and press a button so the browser can see it.',
  },
  connected: { fa: 'وصل است', en: 'Connected' },
  disconnected: { fa: 'قطع است', en: 'Disconnected' },
  virtualConsole: { fa: 'کنسول مقصد', en: 'Target console' },
  startEmu: { fa: 'شروع شبیه‌سازی', en: 'Start Emulation' },
  stopEmu: { fa: 'توقف شبیه‌سازی', en: 'Stop Emulation' },
  emuRunning: { fa: 'شبیه‌سازی فعال', en: 'Emulation running' },
  emuIdle: { fa: 'غیرفعال', en: 'Idle' },

  emuWebTitle: { fa: 'محدودیت مهم', en: 'Important limitation' },
  emuWebBody: {
    fa: 'ساخت دسته مجازی در سطح سیستم‌عامل ویندوز به درایور هسته (مانند ViGEmBus) و برنامه بومی ویندوز نیاز دارد. این نسخه مرورگری، تشخیص دسته، آزمون زنده ورودی‌ها و مدیریت نقشه و پروفایل را واقعا انجام می‌دهد، اما خودِ شبیه‌سازی دسته مجازی در مرورگر ممکن نیست. فهرست زیر وضعیت واقعی پشتیبانی هر کنسول را نشان می‌دهد.',
    en: 'Creating a system-level virtual controller on Windows requires a kernel driver such as ViGEmBus plus a native Windows host app. This browser build genuinely handles detection, live input testing, mapping and profiles, but the virtual-device layer itself cannot run in a browser. The list below shows the real support status of each console.',
  },

  liveInput: { fa: 'نمایش زنده ورودی', en: 'Live input' },
  buttons: { fa: 'دکمه‌ها', en: 'Buttons' },
  sticks: { fa: 'آنالوگ‌ها', en: 'Sticks' },
  triggers: { fa: 'اهرم‌ها', en: 'Triggers' },
  dpad: { fa: 'دکمه جهت‌ها', en: 'D-pad' },
  detectAuto: { fa: 'شناسایی خودکار', en: 'Auto-detect' },
  detectHint: { fa: 'شناسایی خودکار دسته و پرکردن نقشه پیش‌فرض', en: 'Auto-detect the pad and fill the default map' },

  pickTitle: { fa: 'کنسول مقصد را انتخاب کنید', en: 'Choose a target console' },
  pickSub: { fa: 'هر کارت وضعیت واقعی سازگاری را نشان می‌دهد.', en: 'Each card shows the true compatibility status.' },
  compatFull: { fa: 'شبیه‌سازی کامل', en: 'Full emulation' },
  compatDriver: { fa: 'نیازمند درایور ویندوز', en: 'Requires Windows driver' },
  compatLimited: { fa: 'پشتیبانی محدود', en: 'Limited support' },
  select: { fa: 'انتخاب', en: 'Select' },
  selected: { fa: 'انتخاب‌شده', en: 'Selected' },
  config: { fa: 'پیکربندی', en: 'Configure' },

  mapTitle: { fa: 'نقشه دکمه‌ها', en: 'Button mapping' },
  mapSub: {
    fa: 'هر دکمه فیزیکی را به برچسب دلخواه کنسول مقصد وصل کنید.',
    en: 'Bind every physical button to the target console labels.',
  },
  physBtn: { fa: 'دکمه فیزیکی', en: 'Physical button' },
  mapsTo: { fa: 'نقشه می‌شود به', en: 'Maps to' },
  deadZone: { fa: 'ناحیه مرده', en: 'Dead zone' },
  sensitivity: { fa: 'حساسیت', en: 'Sensitivity' },
  invertX: { fa: 'معکوس محور X', en: 'Invert X' },
  invertY: { fa: 'معکوس محور Y', en: 'Invert Y' },
  triggerTh: { fa: 'آستانه اهرم', en: 'Trigger threshold' },
  resetMap: { fa: 'بازگشت به پیش‌فرض', en: 'Restore defaults' },
  saveMap: { fa: 'ذخیره نقشه', en: 'Save mapping' },
  savedOk: { fa: 'ذخیره شد', en: 'Saved' },
  leftStick: { fa: 'آنالوگ چپ', en: 'Left stick' },
  rightStick: { fa: 'آنالوگ راست', en: 'Right stick' },
  pressHint: {
    fa: 'دسته را فشار دهید تا دکمه‌ها در همین صفحه روشن شوند.',
    en: 'Press buttons on the pad to light them up here.',
  },

  profTitle: { fa: 'پروفایل‌های بازی', en: 'Game profiles' },
  profSub: {
    fa: 'برای هر بازی یک پروفایل بسازید و بعدا دوباره بارگذاری کنید.',
    en: 'Create one profile per game and reload it any time.',
  },
  newProfile: { fa: 'پروفایل جدید', en: 'New profile' },
  profName: { fa: 'نام پروفایل', en: 'Profile name' },
  gameName: { fa: 'نام بازی (اختیاری)', en: 'Game name (optional)' },
  saveProfile: { fa: 'ذخیره پروفایل', en: 'Save profile' },
  load: { fa: 'بارگذاری', en: 'Load' },
  del: { fa: 'حذف', en: 'Delete' },
  export: { fa: 'خروجی گرفتن', en: 'Export' },
  exportAll: { fa: 'خروجی همه (برای برنامه ویندوز)', en: 'Export all (for Windows app)' },
  importFile: { fa: 'ورود پروفایل', en: 'Import' },
  noProfiles: { fa: 'هنوز پروفایلی ذخیره نشده است.', en: 'No profiles saved yet.' },
  lastConsole: { fa: 'آخرین کنسول انتخابی', en: 'Last selected console' },

  diagTitle: { fa: 'عیب‌یابی و وضعیت', en: 'Diagnostics' },
  diagSub: {
    fa: 'وضعیت واقعی سخت‌افزار و مرورگر، بدون نمایشگی.',
    en: 'Real hardware and browser status, no theatre.',
  },
  gamepadApi: { fa: 'پشتیبانی Gamepad API', en: 'Gamepad API support' },
  apiYes: { fa: 'پشتیبانی می‌شود', en: 'Supported' },
  apiNo: { fa: 'پشتیبانی نمی‌شود', en: 'Not supported' },
  vibration: { fa: 'آزمون لرزش', en: 'Vibration test' },
  vibPlay: { fa: 'لرزش دسته', en: 'Play vibration' },
  vibNo: { fa: 'این دسته لرزش مرورگری ندارد.', en: 'This pad exposes no browser vibration.' },
  rawJson: { fa: 'شناسه خام دسته', en: 'Raw pad identity' },
  refresh: { fa: 'بازخوانی', en: 'Refresh' },

  helpTitle: { fa: 'راهنما', en: 'Help' },
  helpDriver: { fa: 'درباره درایورها', en: 'About the drivers' },
  helpDriverBody: {
    fa: 'برای شبیه‌سازی واقعی دسته در ویندوز، برنامه بومی به درایور ViGEmBus (برای اکس‌باکس) و HidHide (برای پنهان‌کردن دسته فیزیکی) نیاز دارد. نصب درایور فقط با اجازه مدیر سیستم انجام می‌شود و برنامه بدون درایور، هرگز شبیه‌سازی را جعل نمی‌کند. سایت سازنده: overwolf.github.io/vigem',
    en: 'Real Windows emulation needs the ViGEmBus driver (Xbox targets) and HidHide (to hide the physical pad). Driver install always requires administrator approval, and the app never fakes emulation when a driver is missing. Vendor site: overwolf.github.io/vigem',
  },
  supportMatrix: { fa: 'ماتریس پشتیبانی', en: 'Support matrix' },
  consoleCol: { fa: 'کنسول', en: 'Console' },
  statusCol: { fa: 'وضعیت در این نسخه', en: 'Status in this build' },

  vibrationNudge: { fa: 'آزمون لرزش', en: 'Vibration test' },
  removeMap: { fa: 'بدون نقشه', en: 'Unmapped' },

  notifConnect: { fa: 'دسته وصل شد', en: 'Controller connected' },
  notifDisconnect: { fa: 'دسته قطع شد', en: 'Controller disconnected' },
} as const;

export type Key = keyof typeof dict;

export type TFn = (k: Key) => string;

export function makeT(lang: Lang): TFn {
  return (k: Key) => dict[k][lang];
}
