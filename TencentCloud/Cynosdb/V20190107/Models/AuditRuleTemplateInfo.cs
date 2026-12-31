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

namespace TencentCloud.Cynosdb.V20190107.Models
{
    using System.Collections.Generic;

    public class AuditRuleTemplateInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>规则模板ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleTemplateId")]
        public string RuleTemplateId{ get; set; }

        /// <summary>
        /// <p>规则模板名称。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleTemplateName")]
        public string RuleTemplateName{ get; set; }

        /// <summary>
        /// <p>规则模板的过滤条件</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleFilters")]
        public RuleFilters[] RuleFilters{ get; set; }

        /// <summary>
        /// <p>规则模板描述。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>规则模板创建时间。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateAt")]
        public string CreateAt{ get; set; }

        /// <summary>
        /// <p>规则模板修改时间。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateAt")]
        public string UpdateAt{ get; set; }

        /// <summary>
        /// <p>告警等级。1-低风险，2-中风险，3-高风险。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlarmLevel")]
        public ulong? AlarmLevel{ get; set; }

        /// <summary>
        /// <p>告警策略。0-不告警，1-告警。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlarmPolicy")]
        public ulong? AlarmPolicy{ get; set; }

        /// <summary>
        /// <p>模板状态。0-无任务 ，1-修改中。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public ulong? Status{ get; set; }

        /// <summary>
        /// <p>规则模板应用在哪些实例。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AffectedInstances")]
        public string[] AffectedInstances{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RuleTemplateId", this.RuleTemplateId);
            this.SetParamSimple(map, prefix + "RuleTemplateName", this.RuleTemplateName);
            this.SetParamArrayObj(map, prefix + "RuleFilters.", this.RuleFilters);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "CreateAt", this.CreateAt);
            this.SetParamSimple(map, prefix + "UpdateAt", this.UpdateAt);
            this.SetParamSimple(map, prefix + "AlarmLevel", this.AlarmLevel);
            this.SetParamSimple(map, prefix + "AlarmPolicy", this.AlarmPolicy);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamArraySimple(map, prefix + "AffectedInstances.", this.AffectedInstances);
        }
    }
}

