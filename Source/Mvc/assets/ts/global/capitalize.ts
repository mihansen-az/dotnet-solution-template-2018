function capitalize(input: string, preLower: boolean) {
  if (preLower === undefined) {
    preLower = true;
  }

  if (preLower) {
    input = input.toLowerCase().replace(/\b[a-z]/g, (letter: string) => letter.toUpperCase());
  }
  else {
    input = input.replace(/\b[a-z]/g, (letter: string) => letter.toUpperCase());
  }

  return input;
}
