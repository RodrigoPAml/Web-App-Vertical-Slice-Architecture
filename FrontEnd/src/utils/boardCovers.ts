// Cover gradient per board, picked from the id so a board keeps its color everywhere.
const COVERS = [
  'from-blue-500 to-indigo-600',
  'from-orange-400 to-rose-500',
  'from-emerald-400 to-teal-600',
  'from-violet-500 to-purple-700',
  'from-sky-400 to-blue-600',
  'from-amber-400 to-orange-600',
]

export const boardCover = (id: number): string => COVERS[id % COVERS.length]
