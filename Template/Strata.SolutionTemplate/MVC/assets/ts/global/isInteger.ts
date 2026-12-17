Number.isInteger = Number.isInteger || ((value: any) => typeof value === "number" && isFinite(value) && Math.floor(value) === value);
