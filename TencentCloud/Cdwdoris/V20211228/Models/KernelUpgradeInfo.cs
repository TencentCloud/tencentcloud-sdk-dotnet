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

namespace TencentCloud.Cdwdoris.V20211228.Models
{
    using System.Collections.Generic;

    public class KernelUpgradeInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>目标内核版本号</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetVersion")]
        public string TargetVersion{ get; set; }

        /// <summary>
        /// <p>目标内核完整构建版本号</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetBuildVersion")]
        public string TargetBuildVersion{ get; set; }

        /// <summary>
        /// <p>内核版本升级内容说明</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpgradeContent")]
        public string UpgradeContent{ get; set; }

        /// <summary>
        /// <p>升级风险提示</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskNotice")]
        public string RiskNotice{ get; set; }

        /// <summary>
        /// <p>待执行的预约升级任务 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskId")]
        public long? TaskId{ get; set; }

        /// <summary>
        /// <p>预约升级时间，格式为 YYYY-MM-DD HH:mm:ss</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExecuteTime")]
        public string ExecuteTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TargetVersion", this.TargetVersion);
            this.SetParamSimple(map, prefix + "TargetBuildVersion", this.TargetBuildVersion);
            this.SetParamSimple(map, prefix + "UpgradeContent", this.UpgradeContent);
            this.SetParamSimple(map, prefix + "RiskNotice", this.RiskNotice);
            this.SetParamSimple(map, prefix + "TaskId", this.TaskId);
            this.SetParamSimple(map, prefix + "ExecuteTime", this.ExecuteTime);
        }
    }
}

