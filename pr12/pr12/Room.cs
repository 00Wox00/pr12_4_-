using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr12
{
    internal class Room
    {
        private double length;  
        private double width; 
        private double height;
        private int windowsCount; 
        private double windowHeight; 
        private double windowWidth; 
        public Room(double length, double width, double height,
                   int windowsCount, double windowHeight, double windowWidth)
        {
            this.length = length;
            this.width = width;
            this.height = height;
            this.windowsCount = windowsCount;
            this.windowHeight = windowHeight;
            this.windowWidth = windowWidth;
        }
        public double Length { get { return length; } }
        public double Width { get { return width; } }
        public double Height { get { return height; } }
        public int WindowsCount { get { return windowsCount; } }
        public double WindowHeight { get { return windowHeight; } }
        public double WindowWidth { get { return windowWidth; } }
        public double CalculateArea()
        {
            return length * width;
        }
        public double CalculateVolume()
        {
            return length * width * height;
        }
        public string GetInfo()
        {
            return $"Комната: {length} x {width} x {height}\n" +
                   $"Площадь: {CalculateArea():F2} кв.м\n" +
                   $"Объем: {CalculateVolume():F2} куб.м\n" +
                   $"Окна: {windowsCount} шт. ({windowHeight} x {windowWidth})";
        }
        public string CalculateWallpaperRolls()
        {
            double wallsArea = 2 * (length + width) * height;
            double windowsArea = windowsCount * windowHeight * windowWidth;
            double areaToCover = wallsArea - windowsArea;
            double wallpaperWidth = 0.53;
            double rollLength10 = 10;
            double rolls10 = Math.Ceiling(areaToCover / (rollLength10 * wallpaperWidth));
            double rollLength15 = 15;
            double rolls15 = Math.Ceiling(areaToCover / (rollLength15 * wallpaperWidth));
            return $"Для оклейки стен необходимо:\n" +
                   $"Рулонов 10 м: {rolls10} шт.\n" +
                   $"Рулонов 15 м: {rolls15} шт.";
        }
        public double CalculatePerimeter()
        {
            return 2 * (length + width);
        }
    }
}
