def beolvas(path:str) -> list[int]:
    return [int(sor) for sor in open(path, encoding="utf8")]

def csoportosit(t:list[int]) -> dict[int, int]:
    cs = {}
    for sor in t:
        if sor in cs:
            cs[sor] += 1
        else:
            cs[sor] = 1
    return cs

def max_helye(l:list[tuple[int,int]], eddig:int) -> int:
    legjobb_helye = 0
    for i in range(1,eddig):
        if l[legjobb_helye][1] < l[i][1]:
            legjobb_helye = i
    return legjobb_helye

def top_n(l:list[tuple[int, int]], n:int) -> list[int]:
    for eddig in range(len(l)-1, len(l)-1-n, -1): 
        m = max_helye(l, eddig)
        l[eddig], l[m] = l[m], l[eddig]
    return l[len(l)-n:]

cs = csoportosit(beolvas("input.txt")
(a, _), (b, _,), (c, _) = tuple(top_n([(kulcs, cs[kulcs]) for kulcs in cs], 3))
print(a*b*c)