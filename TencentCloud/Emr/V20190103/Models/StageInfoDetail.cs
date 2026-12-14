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

namespace TencentCloud.Emr.V20190103.Models
{
    using System.Collections.Generic;

    public class StageInfoDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>步骤</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Stage")]
        public string Stage{ get; set; }

        /// <summary>
        /// <p>步骤名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>是否展示</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsShow")]
        public bool? IsShow{ get; set; }

        /// <summary>
        /// <p>是否子流程</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSubFlow")]
        public bool? IsSubFlow{ get; set; }

        /// <summary>
        /// <p>子流程标签</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubFlowFlag")]
        public string SubFlowFlag{ get; set; }

        /// <summary>
        /// <p>步骤运行状态：0:未开始 1:进行中 2:已完成 3:部分完成  -1:失败</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// <p>步骤运行状态描述</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Desc")]
        public string Desc{ get; set; }

        /// <summary>
        /// <p>运行进度</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Progress")]
        public float? Progress{ get; set; }

        /// <summary>
        /// <p>结束时间</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Starttime")]
        public string Starttime{ get; set; }

        /// <summary>
        /// <p>开始时间</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Endtime")]
        public string Endtime{ get; set; }

        /// <summary>
        /// <p>是否有详情信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HadWoodDetail")]
        public bool? HadWoodDetail{ get; set; }

        /// <summary>
        /// <p>Wood子流程Id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WoodJobId")]
        public ulong? WoodJobId{ get; set; }

        /// <summary>
        /// <p>多语言版本Key</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LanguageKey")]
        public string LanguageKey{ get; set; }

        /// <summary>
        /// <p>如果stage失败，失败原因</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailedReason")]
        public string FailedReason{ get; set; }

        /// <summary>
        /// <p>步骤耗时</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeConsuming")]
        public string TimeConsuming{ get; set; }

        /// <summary>
        /// <p>id，前端用</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public long? Id{ get; set; }

        /// <summary>
        /// <p>开始时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }

        /// <summary>
        /// <p>结束时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Stage", this.Stage);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "IsShow", this.IsShow);
            this.SetParamSimple(map, prefix + "IsSubFlow", this.IsSubFlow);
            this.SetParamSimple(map, prefix + "SubFlowFlag", this.SubFlowFlag);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Desc", this.Desc);
            this.SetParamSimple(map, prefix + "Progress", this.Progress);
            this.SetParamSimple(map, prefix + "Starttime", this.Starttime);
            this.SetParamSimple(map, prefix + "Endtime", this.Endtime);
            this.SetParamSimple(map, prefix + "HadWoodDetail", this.HadWoodDetail);
            this.SetParamSimple(map, prefix + "WoodJobId", this.WoodJobId);
            this.SetParamSimple(map, prefix + "LanguageKey", this.LanguageKey);
            this.SetParamSimple(map, prefix + "FailedReason", this.FailedReason);
            this.SetParamSimple(map, prefix + "TimeConsuming", this.TimeConsuming);
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
        }
    }
}

