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

namespace TencentCloud.Wedata.V20210820.Models
{
    using System.Collections.Generic;

    public class CommitRuleGroupTaskRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 规则组ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleGroupId")]
        public ulong? RuleGroupId{ get; set; }

        /// <summary>
        /// 触发类型：1-手动触发，2-调度事件触发，3-周期调度触发
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TriggerType")]
        public ulong? TriggerType{ get; set; }

        /// <summary>
        /// 规则配置列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExecRuleConfig")]
        public RuleConfig[] ExecRuleConfig{ get; set; }

        /// <summary>
        /// 执行配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExecConfig")]
        public RuleExecConfig ExecConfig{ get; set; }

        /// <summary>
        /// 项目ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectId")]
        public string ProjectId{ get; set; }

        /// <summary>
        /// 执行引擎类型，可选值：MYSQL, HIVE, SPARK, LIVY, DLC, GBASE, CDW_PG, TCHouse-P, DORIS, TCHouse-D
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EngineType")]
        public string EngineType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RuleGroupId", this.RuleGroupId);
            this.SetParamSimple(map, prefix + "TriggerType", this.TriggerType);
            this.SetParamArrayObj(map, prefix + "ExecRuleConfig.", this.ExecRuleConfig);
            this.SetParamObj(map, prefix + "ExecConfig.", this.ExecConfig);
            this.SetParamSimple(map, prefix + "ProjectId", this.ProjectId);
            this.SetParamSimple(map, prefix + "EngineType", this.EngineType);
        }
    }
}

