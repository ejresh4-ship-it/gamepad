import { useEffect, useRef, useState } from 'react';
import type { PadSnapshot } from './types';

interface GamepadLike {
  index: number;
  id: string;
  buttons: { pressed: boolean; value: number }[];
  axes: number[];
}

function snapshot(gp: GamepadLike | null): PadSnapshot | null {
  if (!gp) return null;
  return {
    index: gp.index,
    id: gp.id,
    buttons: gp.buttons.map((b) => b.pressed),
    axes: [...gp.axes],
  };
}

export function useGamepads() {
  const supported = typeof navigator !== 'undefined' && 'getGamepads' in navigator;
  const [pads, setPads] = useState<PadSnapshot[]>([]);
  const [connectedIds, setConnectedIds] = useState<string[]>([]);
  const [notice, setNotice] = useState<{ kind: 'connect' | 'disconnect'; id: string } | null>(null);
  const known = useRef<Set<number>>(new Set());

  useEffect(() => {
    if (!supported) return;

    const onConnect = (e: Event) => {
      const gp = (e as GamepadEvent).gamepad;
      known.current.add(gp.index);
      setNotice({ kind: 'connect', id: gp.id });
      setConnectedIds(Array.from(known.current).map(String));
    };
    const onDisconnect = (e: Event) => {
      const gp = (e as GamepadEvent).gamepad;
      known.current.delete(gp.index);
      setNotice({ kind: 'disconnect', id: gp.id });
      setConnectedIds(Array.from(known.current).map(String));
    };

    window.addEventListener('gamepadconnected', onConnect);
    window.addEventListener('gamepaddisconnected', onDisconnect);

    let raf = 0;
    const loop = () => {
      const list = navigator.getGamepads();
      const next: PadSnapshot[] = [];
      for (const gp of list) {
        if (gp) next.push(snapshot(gp as unknown as GamepadLike)!);
      }
      setPads((prev) => {
        const same =
          prev.length === next.length &&
          prev.every((p, i) =>
            p.index === next[i].index &&
            p.id === next[i].id &&
            p.buttons.length === next[i].buttons.length &&
            p.buttons.every((b, j) => b === next[i].buttons[j]) &&
            p.axes.length === next[i].axes.length &&
            p.axes.every((a, j) => a === next[i].axes[j])
          );
        return same ? prev : next;
      });
      raf = requestAnimationFrame(loop);
    };
    raf = requestAnimationFrame(loop);

    return () => {
      window.removeEventListener('gamepadconnected', onConnect);
      window.removeEventListener('gamepaddisconnected', onDisconnect);
      cancelAnimationFrame(raf);
    };
  }, [supported]);

  useEffect(() => {
    if (!notice) return;
    const t = setTimeout(() => setNotice(null), 4000);
    return () => clearTimeout(t);
  }, [notice]);

  return { supported, pads, connectedIds, notice };
}
