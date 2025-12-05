import sys
from pathlib import Path

precursor = """using Shared;

namespace _2025.Solutions;"""


def make_day(day) -> None:

    solutions_path = Path.cwd() / f"Solutions/Day{day}.cs"
    input_path = Path.cwd() / f"Inputs/Day{day}.txt"

    # avoid overwriting
    if Path.exists(solutions_path):
        continue_input = input("Exists, overwrite? (y/n)")
        if continue_input != "y":
            return

    # w creates the file, and allows overwriting
    with open(solutions_path, "w") as file:
        write_cs(day, file)

    with open(input_path, "w") as input_file:
        make_input_file(input_file)

    return


def write_cs(day, file):
    file.write(precursor)
    file.write("\n\n")

    file.write(f"public class Day{day}() : Solution({day})\n")
    file.write("{\n protected override IAnswer Part1()\n{")
    file.write("return new Answer<int>(0,1);}\n\n")

    file.write("\n protected override IAnswer Part2()\n{")
    file.write("return new Answer<int>(0,2);}\n\n}")


def make_input_file(file):
    file.write("Not Implemented")


def main():
    day_to_make = input("Input Day Number")
    day_to_make = int(day_to_make)
    make_day(day_to_make)


if __name__ == "__main__":
    main()
