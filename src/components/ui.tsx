interface CardProps {
  title?: string;
  children: React.ReactNode;
  className?: string;
}

export function Card({ title, children, className = '' }: CardProps) {
  return (
    <section
      className={`rounded-2xl border border-slate-700/60 bg-slate-900/60 p-5 shadow-lg shadow-black/20 backdrop-blur ${className}`}
    >
      {title && (
        <h2 className="mb-4 text-sm font-semibold uppercase tracking-wider text-slate-400">
          {title}
        </h2>
      )}
      {children}
    </section>
  );
}

export function Toggle({
  checked,
  onChange,
  label,
}: {
  checked: boolean;
  onChange: (v: boolean) => void;
  label: string;
}) {
  return (
    <button
      type="button"
      onClick={() => onChange(!checked)}
      className={`flex items-center gap-3 rounded-xl border px-4 py-2 text-sm font-medium transition-all duration-200 ${
        checked
          ? 'border-violet-400/70 bg-violet-500/20 text-violet-200'
          : 'border-slate-700 bg-slate-800/60 text-slate-400 hover:border-slate-500'
      }`}
    >
      <span
        className={`relative h-5 w-9 rounded-full transition-colors duration-200 ${
          checked ? 'bg-violet-500' : 'bg-slate-600'
        }`}
      >
        <span
          className={`absolute top-0.5 h-4 w-4 rounded-full bg-white transition-all duration-200 ${
            checked ? 'start-4.5 translate-x-0 left-[18px]' : 'left-0.5'
          }`}
        />
      </span>
      {label}
    </button>
  );
}

export function Slider({
  value,
  min,
  max,
  step,
  onChange,
  label,
  format,
}: {
  value: number;
  min: number;
  max: number;
  step: number;
  onChange: (v: number) => void;
  label: string;
  format?: (v: number) => string;
}) {
  return (
    <label className="block">
      <span className="mb-1 flex items-center justify-between text-xs text-slate-400">
        <span>{label}</span>
        <span className="font-mono text-sky-300">{format ? format(value) : value.toFixed(2)}</span>
      </span>
      <input
        type="range"
        min={min}
        max={max}
        step={step}
        value={value}
        onChange={(e) => onChange(Number(e.target.value))}
        className="h-2 w-full cursor-pointer appearance-none rounded-full bg-slate-700 accent-violet-500
          [&::-webkit-slider-thumb]:h-4 [&::-webkit-slider-thumb]:w-4 [&::-webkit-slider-thumb]:appearance-none
          [&::-webkit-slider-thumb]:rounded-full [&::-webkit-slider-thumb]:bg-violet-400
          [&::-webkit-slider-thumb]:shadow-[0_0_8px_rgba(167,139,250,0.8)]"
      />
    </label>
  );
}

export function LiveStick({
  x,
  y,
  label,
}: {
  x: number;
  y: number;
  label: string;
}) {
  const cx = 50 + x * 38;
  const cy = 50 - y * 38;
  return (
    <div className="flex flex-col items-center gap-2">
      <div className="relative h-24 w-24 rounded-full border-2 border-slate-700 bg-slate-950/80">
        <div className="absolute inset-1/2 h-px w-full -translate-x-1/2 -translate-y-1/2 bg-slate-800" />
        <div className="absolute inset-1/2 h-full w-px -translate-x-1/2 -translate-y-1/2 bg-slate-800" />
        <div
          className="absolute h-6 w-6 rounded-full bg-gradient-to-br from-violet-400 to-sky-400 shadow-[0_0_12px_rgba(139,92,246,0.7)] transition-transform duration-75"
          style={{ left: `calc(${cx}% - 12px)`, top: `calc(${cy}% - 12px)` }}
        />
      </div>
      <span className="text-xs text-slate-400">{label}</span>
    </div>
  );
}
