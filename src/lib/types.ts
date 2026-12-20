export type ConsoleId =
  | 'xbox360'
  | 'xboxone'
  | 'xboxseries'
  | 'ps3'
  | 'ps4'
  | 'ps5'
  | 'switchpro'
  | 'directinput';

export type StickId = 'left' | 'right';

export interface StickConfig {
  deadZone: number;
  sensitivity: number;
  invertX: boolean;
  invertY: boolean;
}

export interface Mapping {
  buttons: Record<string, string>;
  sticks: Record<StickId, StickConfig>;
  triggerThreshold: number;
}

export interface GameProfile {
  id: string;
  name: string;
  game_name: string | null;
  virtual_console: ConsoleId;
  mapping: Mapping;
  created_at: string;
  updated_at: string;
}

export interface ConsoleDef {
  id: ConsoleId;
  name: string;
  nameFa: string;
  release: string;
  art: string;
  emulated: boolean;
  protocol: string;
  protocolFa: string;
  driver: string;
  driverFa: string;
  notes: string;
  notesFa: string;
  buttonLabels: Record<string, string>;
  accent: string;
}

export interface PadSnapshot {
  index: number;
  id: string;
  buttons: boolean[];
  axes: number[];
}
