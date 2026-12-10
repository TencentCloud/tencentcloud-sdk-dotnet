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

namespace TencentCloud.Apis.V20240801.Models
{
    using System.Collections.Generic;

    public class DescribeModelServicesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>实例</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceID")]
        public string InstanceID{ get; set; }

        /// <summary>
        /// <p>分页参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public long? Offset{ get; set; }

        /// <summary>
        /// <p>分页限制</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public long? Limit{ get; set; }

        /// <summary>
        /// <p>ID列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IDs")]
        public string[] IDs{ get; set; }

        /// <summary>
        /// <p>排除的ID列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NotIDs")]
        public string[] NotIDs{ get; set; }

        /// <summary>
        /// <p>状态：normal，disabled</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>关键词</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Keyword")]
        public string Keyword{ get; set; }

        /// <summary>
        /// <p>模型ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelID")]
        public string ModelID{ get; set; }

        /// <summary>
        /// <p>排序</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sort")]
        public DescribeModelServicesSort Sort{ get; set; }

        /// <summary>
        /// <p>模型类型，OpenAI或Anthropic</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelProtocol")]
        public string ModelProtocol{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceID", this.InstanceID);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamArraySimple(map, prefix + "IDs.", this.IDs);
            this.SetParamArraySimple(map, prefix + "NotIDs.", this.NotIDs);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Keyword", this.Keyword);
            this.SetParamSimple(map, prefix + "ModelID", this.ModelID);
            this.SetParamObj(map, prefix + "Sort.", this.Sort);
            this.SetParamSimple(map, prefix + "ModelProtocol", this.ModelProtocol);
        }
    }
}

