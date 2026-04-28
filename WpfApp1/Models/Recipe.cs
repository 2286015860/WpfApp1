using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace WpfApp1.Models
{
    /// <summary>
    /// 配方数据模型
    /// </summary>
    public class Recipe : INotifyPropertyChanged
    {
        private int id;
        private string recipeNumber;
        private string recipeName;
        private int trackNumber;
        private int tankName;
        private bool valve1;
        private bool valve2;
        private bool valve3;
        private bool valve4;
        private bool valve5;
        private bool valve6;
        private int dualValve1;
        private int dualValve2;
        private float tankLevel;
        private float tankTemperature;

        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// 数据库ID
        /// </summary>
        public int Id
        {
            get { return id; }
            set
            {
                id = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// 配方号
        /// </summary>
        public string RecipeNumber
        {
            get { return recipeNumber; }
            set
            {
                recipeNumber = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// 配方名称
        /// </summary>
        public string RecipeName
        {
            get { return recipeName; }
            set
            {
                recipeName = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// 轨迹号
        /// </summary>
        public int TrackNumber
        {
            get { return trackNumber; }
            set
            {
                trackNumber = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// 水罐名称
        /// </summary>
        public int TankName
        {
            get { return tankName; }
            set
            {
                tankName = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// 阀1是否开启
        /// </summary>
        public bool Valve1
        {
            get { return valve1; }
            set
            {
                valve1 = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// 阀2是否开启
        /// </summary>
        public bool Valve2
        {
            get { return valve2; }
            set
            {
                valve2 = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// 阀3是否开启
        /// </summary>
        public bool Valve3
        {
            get { return valve3; }
            set
            {
                valve3 = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// 阀4是否开启
        /// </summary>
        public bool Valve4
        {
            get { return valve4; }
            set
            {
                valve4 = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// 阀5是否开启
        /// </summary>
        public bool Valve5
        {
            get { return valve5; }
            set
            {
                valve5 = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// 阀6是否开启
        /// </summary>
        public bool Valve6
        {
            get { return valve6; }
            set
            {
                valve6 = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// 双控阀1（1=A, 2=B, 3=C, 0=不选）
        /// </summary>
        public int DualValve1
        {
            get { return dualValve1; }
            set
            {
                dualValve1 = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// 双控阀2（1=A, 2=B, 3=C, 0=不选）
        /// </summary>
        public int DualValve2
        {
            get { return dualValve2; }
            set
            {
                dualValve2 = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// 水罐液位
        /// </summary>
        public float TankLevel
        {
            get { return tankLevel; }
            set
            {
                tankLevel = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// 水罐温度
        /// </summary>
        public float TankTemperature
        {
            get { return tankTemperature; }
            set
            {
                tankTemperature = value;
                OnPropertyChanged();
            }
        }

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>
        /// 创建新的配方对象
        /// </summary>
        public Recipe()
        {
            Id = 0;
            RecipeNumber = string.Empty;
            RecipeName = string.Empty;
            TrackNumber = 0;
            TankName = 0;
            Valve1 = false;
            Valve2 = false;
            Valve3 = false;
            Valve4 = false;
            Valve5 = false;
            Valve6 = false;
            TankLevel = 0.0f;
            TankTemperature = 0.0f;
        }

        /// <summary>
        /// 复制配方
        /// </summary>
        public Recipe Clone()
        {
            return new Recipe
            {
                Id = this.Id,
                RecipeNumber = this.RecipeNumber,
                RecipeName = this.RecipeName,
                TrackNumber = this.TrackNumber,
                TankName = this.TankName,
                Valve1 = this.Valve1,
                Valve2 = this.Valve2,
                Valve3 = this.Valve3,
                Valve4 = this.Valve4,
                Valve5 = this.Valve5,
                Valve6 = this.Valve6,
                TankLevel = this.TankLevel,
                TankTemperature = this.TankTemperature
            };
        }
    }
}
