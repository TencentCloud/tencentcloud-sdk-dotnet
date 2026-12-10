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

namespace TencentCloud.Cfg.V20210820.Models
{
    using System.Collections.Generic;

    public class ModifyTaskRunStatusRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 任务ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskId")]
        public long? TaskId{ get; set; }

        /// <summary>
        /// 任务状态, 1001--未开始 1002--进行中（执行）1003--进行中（暂停）1004--执行结束
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// 执行结果是否符合预期（当前扭转状态为执行结束时，需要必传此字段）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsExpect")]
        public bool? IsExpect{ get; set; }

        /// <summary>
        /// 演习结论（当演习状态转变为执行结束时，需要填写此字段）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Summary")]
        public string Summary{ get; set; }

        /// <summary>
        /// 问题以及改进
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Issue")]
        public string Issue{ get; set; }

        /// <summary>
        /// 演练记录
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Record")]
        public string Record{ get; set; }

        /// <summary>
        /// 
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IncludeRecordInReport")]
        public long? IncludeRecordInReport{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TaskId", this.TaskId);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "IsExpect", this.IsExpect);
            this.SetParamSimple(map, prefix + "Summary", this.Summary);
            this.SetParamSimple(map, prefix + "Issue", this.Issue);
            this.SetParamSimple(map, prefix + "Record", this.Record);
            this.SetParamSimple(map, prefix + "IncludeRecordInReport", this.IncludeRecordInReport);
        }
    }
}

