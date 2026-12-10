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

namespace TencentCloud.Adp.V20260520.Models
{
    using System.Collections.Generic;

    public class AppTriggerGongfengWebhookConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>监听的工蜂事件标识，原值传递，1 至 20 个，如 push、merge_request。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventList")]
        public string[] EventList{ get; set; }

        /// <summary>
        /// <p>工蜂项目 ID 或项目路径，不能为空。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectId")]
        public string ProjectId{ get; set; }

        /// <summary>
        /// <p>分支规则列表，最多 20 个；空表示全部分支。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BranchRuleList")]
        public string[] BranchRuleList{ get; set; }

        /// <summary>
        /// <p>合并请求动作标识，最多 20 个；监听 merge_request 时必填，如 open、merge。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MRActionList")]
        public string[] MRActionList{ get; set; }

        /// <summary>
        /// <p>项目名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectName")]
        public string ProjectName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "EventList.", this.EventList);
            this.SetParamSimple(map, prefix + "ProjectId", this.ProjectId);
            this.SetParamArraySimple(map, prefix + "BranchRuleList.", this.BranchRuleList);
            this.SetParamArraySimple(map, prefix + "MRActionList.", this.MRActionList);
            this.SetParamSimple(map, prefix + "ProjectName", this.ProjectName);
        }
    }
}

