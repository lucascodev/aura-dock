// The pages are written in English, and each other language is a list with the English text on the left.
// The context is for a word that is not translated the same way everywhere: "page|Settings".
export const createTranslator = dictionary => {
  const used = new Set();
  const missing = new Set();

  const translate = (text, context) => {
    if (!dictionary) return text;
    const key = context ? `${context}|${text}` : text;
    used.add(key);
    if (key in dictionary) return dictionary[key];
    missing.add(key);
    return text;
  };

  const getProblems = () => [
    ...[...missing].map(key => `missing: ${key}`),
    ...Object.keys(dictionary ?? {}).filter(key => !used.has(key)).map(key => `not used: ${key}`)
  ];

  return { translate, getProblems };
};
