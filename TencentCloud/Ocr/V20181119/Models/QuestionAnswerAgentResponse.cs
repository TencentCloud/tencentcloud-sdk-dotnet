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

namespace TencentCloud.Ocr.V20181119.Models
{
    using System.Collections.Generic;

    public class QuestionAnswerAgentResponse : TencentCloud.Common.AbstractSSEModel
    {
        
        /// <summary>
        /// <p>事件类型</p><p>枚举值：</p><ul><li>Progress： 处理</li><li>ImagePreprocess： 图像切边增强</li><li>QuestionMarking： 试题批改</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventType")]
        public string EventType{ get; set; }

        /// <summary>
        /// <p>从 0 递增，用于判断丢帧 / 乱序</p><p>枚举值：</p><ul><li>1： 事件处理顺序1</li><li>2： 事件处理顺序2</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventIndex")]
        public string EventIndex{ get; set; }

        /// <summary>
        /// <p>标记当前处理的子阶段</p><p>枚举值：</p><ul><li>ImagePreprocess： 图像切题增强</li><li>Grading： 试题批改</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Stage")]
        public string Stage{ get; set; }

        /// <summary>
        /// <p>任务状态</p><p>枚举值：</p><ul><li>Start： 开始</li><li>Complete： 完成</li><li>End： 结束</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>耗时(ms)</p><p>枚举值：</p><ul><li>852： 耗时852ms</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DurationMs")]
        public string DurationMs{ get; set; }

        /// <summary>
        /// <p>图片/PDF的 Url 地址。</p><p>枚举值：</p><ul><li>https://ocr-demo-1254418846.cos.ap-guangzhou.myqcloud.com/general/GeneralAccurateOCR/GeneralAccurateOCR1.jpg： 图片/PDF的 Url 地址</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageUrl")]
        public string ImageUrl{ get; set; }

        /// <summary>
        /// <p>方法名称</p><p>枚举值：</p><ul><li>CropEnhance： 图像切边增强</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Method")]
        public string Method{ get; set; }

        /// <summary>
        /// <p>预处理后图片宽度</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Width")]
        public string Width{ get; set; }

        /// <summary>
        /// <p>预处理后图片高度</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Height")]
        public string Height{ get; set; }

        /// <summary>
        /// <p>输入图片宽度</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrgWidth")]
        public string OrgWidth{ get; set; }

        /// <summary>
        /// <p>输入图片高度</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrgHeight")]
        public string OrgHeight{ get; set; }

        /// <summary>
        /// <p>旋转角度</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Angle")]
        public string Angle{ get; set; }

        /// <summary>
        /// <p>是否成功执行</p><p>枚举值：</p><ul><li>true： 成功</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Succeeded")]
        public string Succeeded{ get; set; }

        /// <summary>
        /// <p>切题详情</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuestionInfo")]
        public QuestionInfo QuestionInfo{ get; set; }

        /// <summary>
        /// <p>时间戳（毫秒，UTC）</p><p>枚举值：</p><ul><li>1796283137005： 北京时间（UTC+8）：<strong>2026‑11‑02 11:32:17</strong></li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Timestamp")]
        public string Timestamp{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。本接口为流式响应接口，当请求成功时，RequestId 会被放在 HTTP 响应的 Header "X-TC-RequestId" 中。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "EventType", this.EventType);
            this.SetParamSimple(map, prefix + "EventIndex", this.EventIndex);
            this.SetParamSimple(map, prefix + "Stage", this.Stage);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "DurationMs", this.DurationMs);
            this.SetParamSimple(map, prefix + "ImageUrl", this.ImageUrl);
            this.SetParamSimple(map, prefix + "Method", this.Method);
            this.SetParamSimple(map, prefix + "Width", this.Width);
            this.SetParamSimple(map, prefix + "Height", this.Height);
            this.SetParamSimple(map, prefix + "OrgWidth", this.OrgWidth);
            this.SetParamSimple(map, prefix + "OrgHeight", this.OrgHeight);
            this.SetParamSimple(map, prefix + "Angle", this.Angle);
            this.SetParamSimple(map, prefix + "Succeeded", this.Succeeded);
            this.SetParamObj(map, prefix + "QuestionInfo.", this.QuestionInfo);
            this.SetParamSimple(map, prefix + "Timestamp", this.Timestamp);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

