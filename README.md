# Question 3 - Area Calculator
You will be given a sequence of letters followed by numbers, indicating the dimensions of three kinds of shapes: circles, rectangles, and triangles.  Each shape starts with a letter indicating its type: 'C', 'R', 'T'.  Circles will be followed by their radius, Rectangles by their width then height, and Triangles by their base then height.  There will be an empty line between each shape.

The formulas for calculating area:
* Circle: pi * radius^2
* Rectangle: width * height
* Triangle: 0.5 * base * height

For example:

> ```
> T
> 8
> 5
> 
> R
> 12.9
> 91.2
> 
> C
> 4.13
> ```

There is one Triangle with base 8 and height 5, one Rectangle with width 12.9 and height 91.2, and one Circle with radius 4.13.

In this example:
> (0.5 * 8 * 5) + (12.9 * 91.2) + (3.1415 * 4.13^2) = 
> 20 + 1176.48 + 53.5858 = 1250

**What is the rounded sum of the areas of all the shapes?**
