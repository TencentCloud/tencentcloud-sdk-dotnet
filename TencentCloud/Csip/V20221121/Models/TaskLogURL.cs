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

    public class TaskLogURL : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 报告下载临时链接
        /// </summary>
        [Newtonsoft.Json.JsonProperty("URL")]
        public string URL{ get; set; }

        /// <summary>
        /// 任务报告id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogId")]
        public string LogId{ get; set; }

        /// <summary>
        /// 任务报告名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskLogName")]
        public string TaskLogName{ get; set; }

        /// <summary>
        /// APP ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public string AppId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "URL", this.URL);
            this.SetParamSimple(map, prefix + "LogId", this.LogId);
            this.SetParamSimple(map, prefix + "TaskLogName", this.TaskLogName);
            this.SetParamSimple(map, prefix + "AppId", this.AppId);
        }
    }
}

