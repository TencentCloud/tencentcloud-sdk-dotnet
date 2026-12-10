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

namespace TencentCloud.Tione.V20211111.Models
{
    using System.Collections.Generic;

    public class EvaluationOutput : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>输出配置的类型，例如<br>&quot;&quot;: CFS<br>&quot;PUBLIC_DATA_SOURCE&quot;: 数据源<br>&quot;GOOSEFSX&quot;: GooseFSx<br>&quot;COS&quot;: COS</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// <p>相关输出底层配置的ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public string Id{ get; set; }

        /// <summary>
        /// <p>相关输出底层配置的路径</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Path")]
        public string Path{ get; set; }

        /// <summary>
        /// <p>当Type填COS时，填写本字段</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CosPathInfo")]
        public CosPathInfo CosPathInfo{ get; set; }

        /// <summary>
        /// <p>GooseFS配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GooseFSSource")]
        public GooseFS GooseFSSource{ get; set; }

        /// <summary>
        /// GooseFSx 配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GooseFSx")]
        public GooseFSx GooseFSx{ get; set; }

        /// <summary>
        /// GooseFSx 客户端集群 ID，输出到公有数据源且底层为 GooseFSx 时填写
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GooseFSxClientClusterId")]
        public string GooseFSxClientClusterId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "Path", this.Path);
            this.SetParamObj(map, prefix + "CosPathInfo.", this.CosPathInfo);
            this.SetParamObj(map, prefix + "GooseFSSource.", this.GooseFSSource);
            this.SetParamObj(map, prefix + "GooseFSx.", this.GooseFSx);
            this.SetParamSimple(map, prefix + "GooseFSxClientClusterId", this.GooseFSxClientClusterId);
        }
    }
}

