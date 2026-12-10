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

namespace TencentCloud.Dts.V20211206.Models
{
    using System.Collections.Generic;

    public class StepDetailInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>步骤序列</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StepNo")]
        public ulong? StepNo{ get; set; }

        /// <summary>
        /// <p>步骤展现名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StepName")]
        public string StepName{ get; set; }

        /// <summary>
        /// <p>步骤英文标识</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StepId")]
        public string StepId{ get; set; }

        /// <summary>
        /// <p>步骤状态:success(成功)、failed(失败)、running(执行中)、notStarted(未执行)、默认为notStarted</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>当前步骤开始的时间，格式为&quot;yyyy-mm-dd hh:mm:ss&quot;，该字段不存在或者为空是无意义 注意：此字段可能返回 null，表示取不到有效值。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }

        /// <summary>
        /// <p>完成时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FinishTime")]
        public string FinishTime{ get; set; }

        /// <summary>
        /// <p>步骤错误信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StepMessage")]
        public string StepMessage{ get; set; }

        /// <summary>
        /// <p>执行进度</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Percent")]
        public ulong? Percent{ get; set; }

        /// <summary>
        /// <p>错误信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Errors")]
        public ProcessStepTip[] Errors{ get; set; }

        /// <summary>
        /// <p>告警提示</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Warnings")]
        public ProcessStepTip[] Warnings{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "StepNo", this.StepNo);
            this.SetParamSimple(map, prefix + "StepName", this.StepName);
            this.SetParamSimple(map, prefix + "StepId", this.StepId);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "FinishTime", this.FinishTime);
            this.SetParamSimple(map, prefix + "StepMessage", this.StepMessage);
            this.SetParamSimple(map, prefix + "Percent", this.Percent);
            this.SetParamArrayObj(map, prefix + "Errors.", this.Errors);
            this.SetParamArrayObj(map, prefix + "Warnings.", this.Warnings);
        }
    }
}

