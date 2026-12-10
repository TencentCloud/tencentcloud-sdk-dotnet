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

namespace TencentCloud.Oceanus.V20190422.Models
{
    using System.Collections.Generic;

    public class DescribeJobDetailRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>flink rest api 路径</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Path")]
        public string Path{ get; set; }

        /// <summary>
        /// <p>作业id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobSerialId")]
        public string JobSerialId{ get; set; }

        /// <summary>
        /// <p>请求rest api 方法</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Method")]
        public string Method{ get; set; }

        /// <summary>
        /// <p>作业实例id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobInstanceSerialId")]
        public string JobInstanceSerialId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Path", this.Path);
            this.SetParamSimple(map, prefix + "JobSerialId", this.JobSerialId);
            this.SetParamSimple(map, prefix + "Method", this.Method);
            this.SetParamSimple(map, prefix + "JobInstanceSerialId", this.JobInstanceSerialId);
        }
    }
}

