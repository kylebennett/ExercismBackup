let bandValues = new Map<string, string>([
  ["black", "0"],
  ["brown", "1"],
  ["red", "2"],
  ["orange", "3"],
  ["yellow", "4"],
  ["green", "5"],
  ["blue", "6"],
  ["violet", "7"],
  ["grey", "8"],
  ["white", "9"],
  ]);


export function decodedValue(bands: string[]): number{
  let first = bandValues.get(bands[0]);
  let second  = bandValues.get(bands[1])
  return Number.parseInt((first? first : "0") + (second? second : "0"));
}
