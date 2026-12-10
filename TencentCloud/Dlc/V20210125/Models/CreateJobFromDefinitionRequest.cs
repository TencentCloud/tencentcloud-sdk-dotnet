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

namespace TencentCloud.Dlc.V20210125.Models
{
    using System.Collections.Generic;

    public class CreateJobFromDefinitionRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>作业定义 ID（由 CreateJobDefinition 返回）。必填。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobDefinitionId")]
        public string JobDefinitionId{ get; set; }

        /// <summary>
        /// <p>任务渠道标签：非空则覆盖定义上的渠道，否则继承定义值。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobSource")]
        public string JobSource{ get; set; }

        /// <summary>
        /// <p>任务子渠道标签：非空则覆盖定义上的子渠道，否则继承定义值。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceExtra")]
        public string SourceExtra{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "JobDefinitionId", this.JobDefinitionId);
            this.SetParamSimple(map, prefix + "JobSource", this.JobSource);
            this.SetParamSimple(map, prefix + "SourceExtra", this.SourceExtra);
        }
    }
}

