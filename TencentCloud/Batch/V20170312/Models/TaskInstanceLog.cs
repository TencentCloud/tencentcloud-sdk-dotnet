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

namespace TencentCloud.Batch.V20170312.Models
{
    using System.Collections.Generic;

    public class TaskInstanceLog : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 任务实例
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskInstanceIndex")]
        public ulong? TaskInstanceIndex{ get; set; }

        /// <summary>
        /// 标准输出日志（Base64编码，解码后最大日志长度2048字节）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StdoutLog")]
        public string StdoutLog{ get; set; }

        /// <summary>
        /// 标准错误日志（Base64编码，解码后最大日志长度2048字节）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StderrLog")]
        public string StderrLog{ get; set; }

        /// <summary>
        /// 标准输出重定向路径
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StdoutRedirectPath")]
        public string StdoutRedirectPath{ get; set; }

        /// <summary>
        /// 标准错误重定向路径
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StderrRedirectPath")]
        public string StderrRedirectPath{ get; set; }

        /// <summary>
        /// 标准输出重定向文件名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StdoutRedirectFileName")]
        public string StdoutRedirectFileName{ get; set; }

        /// <summary>
        /// 标准错误重定向文件名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StderrRedirectFileName")]
        public string StderrRedirectFileName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TaskInstanceIndex", this.TaskInstanceIndex);
            this.SetParamSimple(map, prefix + "StdoutLog", this.StdoutLog);
            this.SetParamSimple(map, prefix + "StderrLog", this.StderrLog);
            this.SetParamSimple(map, prefix + "StdoutRedirectPath", this.StdoutRedirectPath);
            this.SetParamSimple(map, prefix + "StderrRedirectPath", this.StderrRedirectPath);
            this.SetParamSimple(map, prefix + "StdoutRedirectFileName", this.StdoutRedirectFileName);
            this.SetParamSimple(map, prefix + "StderrRedirectFileName", this.StderrRedirectFileName);
        }
    }
}

