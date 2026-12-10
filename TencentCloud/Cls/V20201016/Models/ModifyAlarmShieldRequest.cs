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

namespace TencentCloud.Cls.V20201016.Models
{
    using System.Collections.Generic;

    public class ModifyAlarmShieldRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 屏蔽规则ID。-通过[获取告警屏蔽配置规则](https://cloud.tencent.com/document/api/614/103650)获取屏蔽规则ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskId")]
        public string TaskId{ get; set; }

        /// <summary>
        /// 通知渠道组id。-通过[获取告警屏蔽配置规则](https://cloud.tencent.com/document/api/614/103650)获取通知渠道组id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlarmNoticeId")]
        public string AlarmNoticeId{ get; set; }

        /// <summary>
        /// 屏蔽开始时间，秒级(s)时间戳。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public ulong? StartTime{ get; set; }

        /// <summary>
        /// 屏蔽结束时间，秒级(s)时间戳。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public ulong? EndTime{ get; set; }

        /// <summary>
        /// 屏蔽类型。1：屏蔽所有通知，2：按照Rule参数屏蔽匹配规则的通知。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public ulong? Type{ get; set; }

        /// <summary>
        /// 屏蔽规则，当Type为2时必填。规则填写方式详见[产品文档](https://cloud.tencent.com/document/product/614/103178#rule)。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Rule")]
        public string Rule{ get; set; }

        /// <summary>
        /// 屏蔽原因。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Reason")]
        public string Reason{ get; set; }

        /// <summary>
        /// 规则状态。只有规则状态为生效中（status:1）时，才能将其修改为已失效（status:2）。
        /// 枚举：0（未生效），1（生效中），2（已失效）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public ulong? Status{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TaskId", this.TaskId);
            this.SetParamSimple(map, prefix + "AlarmNoticeId", this.AlarmNoticeId);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "Rule", this.Rule);
            this.SetParamSimple(map, prefix + "Reason", this.Reason);
            this.SetParamSimple(map, prefix + "Status", this.Status);
        }
    }
}

