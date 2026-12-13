import sys


def mf_trapezoid(x, a, b, c, d):
    if b <= x <= c:
        return 1.0
    if a < x < b:
        return (x - a) / (b - a)
    if c < x < d:
        return (d - x) / (d - c)
    return 0.0


def mf_triangle(x, a, b, c):
    if x == b:
        return 1.0
    if a < x < b:
        return (x - a) / (b - a)
    if b < x < c:
        return (c - x) / (c - b)
    return 0.0


def fuzzify_input(x):
    # Normalized [1.0, 5.0] scale keeps membership invariant when question counts change via CRUD.
    return [
        mf_trapezoid(x, 1.0, 1.0, 2.0, 3.0),
        mf_triangle(x, 2.0, 3.0, 4.0),
        mf_trapezoid(x, 3.0, 4.0, 5.0, 5.0),
    ]


KURANG = 0
CUKUP = 1
BAIK = 2

# 81 aturan Fuzzy Mamdani: (Pedagogik, Profesional, Kepribadian, Sosial) -> Output
RULES = {
    # Pedagogik = Kurang (R01-R27)
    (KURANG, KURANG, KURANG, KURANG): KURANG,
    (KURANG, KURANG, KURANG, CUKUP):  KURANG,
    (KURANG, KURANG, KURANG, BAIK):   KURANG,
    (KURANG, KURANG, CUKUP,  KURANG): KURANG,
    (KURANG, KURANG, CUKUP,  CUKUP):  KURANG,
    (KURANG, KURANG, CUKUP,  BAIK):   KURANG,
    (KURANG, KURANG, BAIK,   KURANG): KURANG,
    (KURANG, KURANG, BAIK,   CUKUP):  KURANG,
    (KURANG, KURANG, BAIK,   BAIK):   KURANG,
    (KURANG, CUKUP,  KURANG, KURANG): KURANG,
    (KURANG, CUKUP,  KURANG, CUKUP):  KURANG,
    (KURANG, CUKUP,  KURANG, BAIK):   KURANG,
    (KURANG, CUKUP,  CUKUP,  KURANG): KURANG,
    (KURANG, CUKUP,  CUKUP,  CUKUP):  CUKUP,
    (KURANG, CUKUP,  CUKUP,  BAIK):   CUKUP,
    (KURANG, CUKUP,  BAIK,   KURANG): KURANG,
    (KURANG, CUKUP,  BAIK,   CUKUP):  CUKUP,
    (KURANG, CUKUP,  BAIK,   BAIK):   CUKUP,
    (KURANG, BAIK,   KURANG, KURANG): KURANG,
    (KURANG, BAIK,   KURANG, CUKUP):  KURANG,
    (KURANG, BAIK,   KURANG, BAIK):   KURANG,
    (KURANG, BAIK,   CUKUP,  KURANG): KURANG,
    (KURANG, BAIK,   CUKUP,  CUKUP):  CUKUP,
    (KURANG, BAIK,   CUKUP,  BAIK):   CUKUP,
    (KURANG, BAIK,   BAIK,   KURANG): KURANG,
    (KURANG, BAIK,   BAIK,   CUKUP):  CUKUP,
    (KURANG, BAIK,   BAIK,   BAIK):   CUKUP,

    # Pedagogik = Cukup (R28-R54)
    (CUKUP,  KURANG, KURANG, KURANG): KURANG,
    (CUKUP,  KURANG, KURANG, CUKUP):  KURANG,
    (CUKUP,  KURANG, KURANG, BAIK):   KURANG,
    (CUKUP,  KURANG, CUKUP,  KURANG): KURANG,
    (CUKUP,  KURANG, CUKUP,  CUKUP):  CUKUP,
    (CUKUP,  KURANG, CUKUP,  BAIK):   CUKUP,
    (CUKUP,  KURANG, BAIK,   KURANG): KURANG,
    (CUKUP,  KURANG, BAIK,   CUKUP):  CUKUP,
    (CUKUP,  KURANG, BAIK,   BAIK):   CUKUP,
    (CUKUP,  CUKUP,  KURANG, KURANG): KURANG,
    (CUKUP,  CUKUP,  KURANG, CUKUP):  CUKUP,
    (CUKUP,  CUKUP,  KURANG, BAIK):   CUKUP,
    (CUKUP,  CUKUP,  CUKUP,  KURANG): CUKUP,
    (CUKUP,  CUKUP,  CUKUP,  CUKUP):  CUKUP,
    (CUKUP,  CUKUP,  CUKUP,  BAIK):   CUKUP,
    (CUKUP,  CUKUP,  BAIK,   KURANG): CUKUP,
    (CUKUP,  CUKUP,  BAIK,   CUKUP):  CUKUP,
    (CUKUP,  CUKUP,  BAIK,   BAIK):   BAIK,
    (CUKUP,  BAIK,   KURANG, KURANG): KURANG,
    (CUKUP,  BAIK,   KURANG, CUKUP):  CUKUP,
    (CUKUP,  BAIK,   KURANG, BAIK):   CUKUP,
    (CUKUP,  BAIK,   CUKUP,  KURANG): CUKUP,
    (CUKUP,  BAIK,   CUKUP,  CUKUP):  CUKUP,
    (CUKUP,  BAIK,   CUKUP,  BAIK):   BAIK,
    (CUKUP,  BAIK,   BAIK,   KURANG): CUKUP,
    (CUKUP,  BAIK,   BAIK,   CUKUP):  BAIK,
    (CUKUP,  BAIK,   BAIK,   BAIK):   BAIK,

    # Pedagogik = Baik (R55-R81)
    (BAIK,   KURANG, KURANG, KURANG): KURANG,
    (BAIK,   KURANG, KURANG, CUKUP):  KURANG,
    (BAIK,   KURANG, KURANG, BAIK):   KURANG,
    (BAIK,   KURANG, CUKUP,  KURANG): KURANG,
    (BAIK,   KURANG, CUKUP,  CUKUP):  CUKUP,
    (BAIK,   KURANG, CUKUP,  BAIK):   CUKUP,
    (BAIK,   KURANG, BAIK,   KURANG): KURANG,
    (BAIK,   KURANG, BAIK,   CUKUP):  CUKUP,
    (BAIK,   KURANG, BAIK,   BAIK):   CUKUP,
    (BAIK,   CUKUP,  KURANG, KURANG): KURANG,
    (BAIK,   CUKUP,  KURANG, CUKUP):  CUKUP,
    (BAIK,   CUKUP,  KURANG, BAIK):   CUKUP,
    (BAIK,   CUKUP,  CUKUP,  KURANG): CUKUP,
    (BAIK,   CUKUP,  CUKUP,  CUKUP):  CUKUP,
    (BAIK,   CUKUP,  CUKUP,  BAIK):   BAIK,
    (BAIK,   CUKUP,  BAIK,   KURANG): CUKUP,
    (BAIK,   CUKUP,  BAIK,   CUKUP):  BAIK,
    (BAIK,   CUKUP,  BAIK,   BAIK):   BAIK,
    (BAIK,   BAIK,   KURANG, KURANG): KURANG,
    (BAIK,   BAIK,   KURANG, CUKUP):  CUKUP,
    (BAIK,   BAIK,   KURANG, BAIK):   CUKUP,
    (BAIK,   BAIK,   CUKUP,  KURANG): CUKUP,
    (BAIK,   BAIK,   CUKUP,  CUKUP):  BAIK,
    (BAIK,   BAIK,   CUKUP,  BAIK):   BAIK,
    (BAIK,   BAIK,   BAIK,   KURANG): CUKUP,
    (BAIK,   BAIK,   BAIK,   CUKUP):  BAIK,
    (BAIK,   BAIK,   BAIK,   BAIK):   BAIK,
}


def mu_output(z, mk, mc, mb):
    return max(
        min(mf_trapezoid(z, 0.0, 0.0, 25.0, 50.0), mk),
        min(mf_triangle(z, 25.0, 50.0, 75.0), mc),
        min(mf_trapezoid(z, 50.0, 75.0, 100.0, 100.0), mb),
    )


def defuzzify_centroid_integral(mk, mc, mb):
    # Breakpoints cover all knots, clip heights, and ramp intersections on [0, 100].
    # shortcut: hardcoded to output MF knots [0, 25, 50, 75, 100], update if output MFs change.
    pts = {
        0.0, 25.0, 37.5, 50.0, 62.5, 75.0, 100.0,
        50.0 - 25.0 * mk, 25.0 + 25.0 * mk,
        25.0 + 25.0 * mc, 50.0 - 25.0 * mc, 75.0 - 25.0 * mc, 50.0 + 25.0 * mc,
        50.0 + 25.0 * mb, 75.0 - 25.0 * mb,
    }
    xs = sorted(p for p in pts if 0.0 <= p <= 100.0)

    total_area = 0.0
    total_moment = 0.0
    for i in range(len(xs) - 1):
        p, q = xs[i], xs[i + 1]
        if q - p < 1e-12:
            continue
        y1 = mu_output(p, mk, mc, mb)
        y2 = mu_output(q, mk, mc, mb)
        a = (y2 - y1) / (q - p)
        b = y1 - a * p
        total_area += (a / 2.0) * (q**2 - p**2) + b * (q - p)
        total_moment += (a / 3.0) * (q**3 - p**3) + (b / 2.0) * (q**2 - p**2)

    return (total_moment / total_area) if total_area > 0.0 else 0.0


def infer(ped, pro, kep, sos):
    for name, val in (("pedagogik", ped), ("profesional", pro), ("kepribadian", kep), ("sosial", sos)):
        if not (1.0 <= val <= 5.0):
            raise ValueError(f"Input {name} harus berada pada rentang [1.0, 5.0], diterima: {val}")

    mp = fuzzify_input(ped)
    mr = fuzzify_input(pro)
    mk = fuzzify_input(kep)
    ms = fuzzify_input(sos)

    out_mu = [0.0, 0.0, 0.0]
    for (i, j, k, l), cls in RULES.items():
        alpha = min(mp[i], mr[j], mk[k], ms[l])
        if alpha > out_mu[cls]:
            out_mu[cls] = alpha

    skor = defuzzify_centroid_integral(out_mu[0], out_mu[1], out_mu[2])
    if skor < 37.5:
        predikat = "Kurang"
    elif skor <= 62.5:
        predikat = "Cukup"
    else:
        predikat = "Baik"

    return skor, predikat, out_mu


def run_self_tests():
    assert len(RULES) == 81, len(RULES)

    s, p, _ = infer(1.0, 1.0, 1.0, 1.0)
    assert abs(s - 19.4444) < 0.01 and p == "Kurang", (s, p)

    s, p, _ = infer(2.0, 2.0, 2.0, 2.0)
    assert abs(s - 19.4444) < 0.01 and p == "Kurang", (s, p)

    s, p, _ = infer(3.0, 3.0, 3.0, 3.0)
    assert abs(s - 50.0) < 0.01 and p == "Cukup", (s, p)

    s, p, _ = infer(4.0, 4.0, 4.0, 4.0)
    assert abs(s - 80.5556) < 0.01 and p == "Baik", (s, p)

    s, p, _ = infer(5.0, 5.0, 5.0, 5.0)
    assert abs(s - 80.5556) < 0.01 and p == "Baik", (s, p)

    s, p, om = infer(3.5, 3.5, 3.5, 3.5)
    assert om == [0.0, 0.5, 0.5] and p == "Baik" and s > 62.5, (s, p, om)

    s, p, _ = infer(4.2, 4.2, 4.2, 1.8)
    assert abs(s - 50.0) < 0.01 and p == "Cukup", (s, p)

    s, p, _ = infer(1.8, 4.2, 1.8, 4.2)
    assert p == "Kurang", (s, p)

    s, p, om = infer(3.9778, 3.8000, 4.0667, 3.5000)
    assert abs(s - 76.9815) < 0.001 and p == "Baik" and abs(om[1] - 0.0222) < 1e-9 and abs(om[2] - 0.5) < 1e-9, (s, p, om)

    for bad in (0.5, 5.5):
        try:
            infer(bad, 3.0, 3.0, 3.0)
            raise AssertionError(f"Out-of-range input {bad} should fail")
        except ValueError:
            pass


def main():
    if len(sys.argv) == 2 and sys.argv[1] == "--test":
        run_self_tests()
        print("OK")
        return

    if len(sys.argv) != 5:
        sys.stderr.write("Penggunaan: python fuzzy_edom.py <ped> <pro> <kep> <sos>\n")
        sys.exit(1)

    try:
        ped = float(sys.argv[1])
        pro = float(sys.argv[2])
        kep = float(sys.argv[3])
        sos = float(sys.argv[4])
        skor, predikat, out_mu = infer(ped, pro, kep, sos)
    except ValueError as err:
        sys.stderr.write(str(err) + "\n")
        sys.exit(1)

    print(
        f'{{"skor": {skor:.2f}, "predikat": "{predikat}", '
        f'"agregasi": {{"kurang": {out_mu[0]:.4f}, "cukup": {out_mu[1]:.4f}, "baik": {out_mu[2]:.4f}}}}}'
    )


if __name__ == "__main__":
    main()
