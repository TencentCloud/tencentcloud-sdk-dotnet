/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Iotexplorer.V20190423.Models
{
    using System.Collections.Generic;

    public class SeeComprehensionConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>拓展的目标及事件检测类别<br>枚举值：</p><ul><li>person：人</li><li>vehicle：车辆</li><li>cat：猫</li><li>dog：狗</li><li>package：快递包裹</li><li>license_plate：车牌</li><li>fire：火焰</li><li>smoke：烟雾</li><li>delivery_man：快递员/外卖员</li><li>pet：有宠物</li><li>pet_scratching_door：宠物挠门</li><li>pet_barking：宠物吠叫</li><li>pet_damaging：宠物损坏家具</li><li>pet_eating：宠物进食</li><li>person_playing_with_pet：人与宠物玩耍</li><li>pet_close_to_camera：宠物靠近摄像头</li><li>animal_lying：有动物躺/趴在地上</li><li>child：有小孩</li><li>child_near_water：小孩靠近水域</li><li>child_falling：小孩摔倒</li><li>child_climbing_window：小孩攀爬室内窗户</li><li>child_entering_kitchen：小孩进入厨房</li><li>child_playing_danger_item：小孩玩危险物品</li><li>child_writing：小孩写作业</li><li>baby：有婴儿</li><li>baby_crying：婴儿哭闹</li><li>baby_dropping：婴儿跌落床铺</li><li>person_holding_baby：有人抱起婴儿</li><li>baby_rolling：婴儿翻滚</li><li>elderly：有老人</li><li>elderly_falling：老人摔倒</li><li>elderly_eating：老人用餐</li><li>elderly_using_stove：老人使用灶具</li><li>vehicle_parking：车辆停靠</li><li>vehicle_entering：车辆进入</li><li>vehicle_exiting：车辆离开</li><li>person_feeding_animal：有人投喂牲畜</li><li>animal_wild_intrusion：野生动物入侵</li><li>throwing_into_water：有人投掷物品</li><li>loitering_near_water：有人岸边逗留</li><li>fishing：有人钓鱼</li><li>net_fishing：有人撒网</li><li>person_carrying_fishing_gear：有人携带渔具</li><li>person_carrying_object：有人搬运物品</li><li>person_taking_goods：有人拿商品</li><li>person_night_moving：夜间有人移动</li><li>crowd：多人聚集</li><li>person_picking_fruit：有人采摘果实</li><li>person_at_cashier：有人在收银台</li><li>person_climbing_fence：有人翻围墙</li><li>person_carrying_bag：有人携带包裹</li><li>person_entering_farm：人员进入农场</li><li>person_entering_store：人员进入店铺</li><li>person_falling：有人跌倒</li><li>staff_absent：员工离岗</li><li>uniform_abnormal：未穿工服</li><li>using_mobile_phone：使用手机</li><li>smoking：有人吸烟</li><li>knife：有人持刀</li><li>gun：有人持枪</li><li>hurt：有人受伤流血</li><li>fight：有人打架</li><li>door_window_open：门窗被开启</li><li>fireworks：有人燃放烟花爆竹</li><li>no_signal：视频画面异常（无信号等）</li><li>camera_angle_abnormal：摄像头角度异常</li><li>person_motionless：有人且其姿势保持静止</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DetectTypes")]
        public string[] DetectTypes{ get; set; }

        /// <summary>
        /// <p>使该视频 / 图片录入搜索库，后续可进行搜索</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableSearch")]
        public bool? EnableSearch{ get; set; }

        /// <summary>
        /// <p>主输出语言，可选值包括：</p><ul><li><code>zh</code> 中文（默认值）</li><li><code>en</code> 英语</li><li><code>ja</code> 日语</li><li><code>ko</code> 韩文</li><li><code>pt-BR</code> 葡萄牙语（巴西）</li><li><code>th</code> 泰语</li><li><code>ms</code> 马来语</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputLang")]
        public string OutputLang{ get; set; }

        /// <summary>
        /// <p>次选输出语言，可选值包括：</p><ul><li><code>zh</code> 中文</li><li><code>en</code> 英语</li><li><code>ja</code> 日语</li><li><code>ko</code> 韩文</li><li><code>pt-BR</code> 葡萄牙语（巴西）</li><li><code>th</code> 泰语</li><li><code>ms</code> 马来语</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlternativeOutputLang")]
        public string AlternativeOutputLang{ get; set; }

        /// <summary>
        /// <p>多摄像头布局定义。可选值包括：</p><ul><li><p>单摄（默认值）：<code>Single</code></p></li><li><p>双摄（纵向排列）- 全部画面：<code>Vertical,Num=2,Index=0;1</code></p></li><li><p>双摄（纵向排列）- 画面1：<code>Vertical,Num=2,Index=0</code></p></li><li><p>双摄（纵向排列）- 画面2：<code>Vertical,Num=2,Index=1</code></p></li><li><p>三摄（纵向排列）- 全部画面：<code>Vertical,Num=3,Index=0;1;2</code></p></li><li><p>三摄（纵向排列）- 画面1：<code>Vertical,Num=3,Index=0</code></p></li><li><p>三摄（纵向排列）- 画面2：<code>Vertical,Num=3,Index=1</code></p></li><li><p>三摄（纵向排列）- 画面3：<code>Vertical,Num=3,Index=2</code></p></li><li><p>三摄（纵向排列）- 画面1+2：<code>Vertical,Num=3,Index=0;1</code></p></li><li><p>三摄（纵向排列）- 画面1+3：<code>Vertical,Num=3,Index=0;2</code></p></li><li><p>三摄（纵向排列）- 画面2+3：<code>Vertical,Num=3,Index=1;2</code></p></li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MultiCameraLayout")]
        public string MultiCameraLayout{ get; set; }

        /// <summary>
        /// <p>自定义检测标签</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomDetectQueries")]
        public VisionCustomDetectQuery[] CustomDetectQueries{ get; set; }

        /// <summary>
        /// <p>最大处理的输入视频时长，单位：秒（仅对视频输入生效）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxDuration")]
        public long? MaxDuration{ get; set; }

        /// <summary>
        /// <p>是否生成关键词</p><p>默认值：false</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableKeywords")]
        public bool? EnableKeywords{ get; set; }

        /// <summary>
        /// <p>自定义摘要提示词</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SummaryPrompt")]
        public string SummaryPrompt{ get; set; }

        /// <summary>
        /// <p>是否开启人脸检测</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableFaceDetection")]
        public bool? EnableFaceDetection{ get; set; }

        /// <summary>
        /// <p>画面旋转角度</p><p>枚举值：</p><ul><li>0： 不旋转</li><li>90： 顺时针旋转90度</li><li>-90： 逆时针旋转90度</li><li>180： 旋转180度</li></ul><p>默认值：0</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InputRotateDegree")]
        public long? InputRotateDegree{ get; set; }

        /// <summary>
        /// <p>开启扩展字段输出</p><p>枚举值：</p><ul><li>true： 开启</li><li>false： 关闭</li></ul><p>默认值：false</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableExtendedOutput")]
        public bool? EnableExtendedOutput{ get; set; }

        /// <summary>
        /// <p>自定义扩展输出的提示词（目前仅支持覆盖 custom）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtendedOutputPrompts")]
        public SeeExtendedOutputPrompt[] ExtendedOutputPrompts{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "DetectTypes.", this.DetectTypes);
            this.SetParamSimple(map, prefix + "EnableSearch", this.EnableSearch);
            this.SetParamSimple(map, prefix + "OutputLang", this.OutputLang);
            this.SetParamSimple(map, prefix + "AlternativeOutputLang", this.AlternativeOutputLang);
            this.SetParamSimple(map, prefix + "MultiCameraLayout", this.MultiCameraLayout);
            this.SetParamArrayObj(map, prefix + "CustomDetectQueries.", this.CustomDetectQueries);
            this.SetParamSimple(map, prefix + "MaxDuration", this.MaxDuration);
            this.SetParamSimple(map, prefix + "EnableKeywords", this.EnableKeywords);
            this.SetParamSimple(map, prefix + "SummaryPrompt", this.SummaryPrompt);
            this.SetParamSimple(map, prefix + "EnableFaceDetection", this.EnableFaceDetection);
            this.SetParamSimple(map, prefix + "InputRotateDegree", this.InputRotateDegree);
            this.SetParamSimple(map, prefix + "EnableExtendedOutput", this.EnableExtendedOutput);
            this.SetParamArrayObj(map, prefix + "ExtendedOutputPrompts.", this.ExtendedOutputPrompts);
        }
    }
}

