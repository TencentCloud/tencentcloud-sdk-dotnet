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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class AiScheduleInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>AI 定时任务 ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScheduleId")]
        public string ScheduleId{ get; set; }

        /// <summary>
        /// <p>任务名称。最大 128 字符。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>执行提示词。最大 2048 字符。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Prompts")]
        public string Prompts{ get; set; }

        /// <summary>
        /// <p>状态。取值：1（已启用）、2（已停用）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// <p>触发器</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Triggers")]
        public AiScheduleTriggerInfo[] Triggers{ get; set; }

        /// <summary>
        /// <p>最大触发次数，0 表示无限制。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxFireCount")]
        public long? MaxFireCount{ get; set; }

        /// <summary>
        /// <p>已触发次数。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CurrentFireCount")]
        public long? CurrentFireCount{ get; set; }

        /// <summary>
        /// <p>生效开始时间，Unix 毫秒时间戳，0 表示立即生效。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public long? StartTime{ get; set; }

        /// <summary>
        /// <p>生效结束时间，Unix 毫秒时间戳，0 表示永不过期。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public long? EndTime{ get; set; }

        /// <summary>
        /// <p>创建时间，Unix 毫秒时间戳。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public long? CreateTime{ get; set; }

        /// <summary>
        /// <p>更新时间，Unix 毫秒时间戳。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public long? UpdateTime{ get; set; }

        /// <summary>
        /// <p>身份信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Identity")]
        public AIScheduleUserIdentity Identity{ get; set; }

        /// <summary>
        /// <p>定时任务类型：HUNT=狩猎分析定时任务；普通任务不返回该字段（缺省按普通任务处理）</p><p>枚举值：</p><ul><li>HUNT： 狩猎分析定时任务</li></ul><p>默认值：GENERAL</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScheduleType")]
        public string ScheduleType{ get; set; }

        /// <summary>
        /// <p>狩猎分析定时任务的配置主键，仅 ScheduleType=HUNT 时返回；供编辑态回显与修改任务定位配置记录</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConfigId")]
        public string ConfigId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ScheduleId", this.ScheduleId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Prompts", this.Prompts);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamArrayObj(map, prefix + "Triggers.", this.Triggers);
            this.SetParamSimple(map, prefix + "MaxFireCount", this.MaxFireCount);
            this.SetParamSimple(map, prefix + "CurrentFireCount", this.CurrentFireCount);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamObj(map, prefix + "Identity.", this.Identity);
            this.SetParamSimple(map, prefix + "ScheduleType", this.ScheduleType);
            this.SetParamSimple(map, prefix + "ConfigId", this.ConfigId);
        }
    }
}

