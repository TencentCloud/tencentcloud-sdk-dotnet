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

    public class EvaluationMountSpec : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>挂载路径</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MappingPath")]
        public string MappingPath{ get; set; }

        /// <summary>
        /// <p>类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// <p>数据源</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublicDataSource")]
        public PublicDataSourceFS PublicDataSource{ get; set; }

        /// <summary>
        /// <p>GooseFSx配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GooseFSx")]
        public GooseFSx GooseFSx{ get; set; }

        /// <summary>
        /// <p>数据集配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublicDataset")]
        public DataSetConfig PublicDataset{ get; set; }

        /// <summary>
        /// <p>COS配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CosPathInfo")]
        public CosPathInfo CosPathInfo{ get; set; }

        /// <summary>
        /// <p>GooseFS配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GooseFSSource")]
        public GooseFS GooseFSSource{ get; set; }

        /// <summary>
        /// <p>用于 PublicDataset 和 PublicDataSource 中底层为 GooseFSx 的情况</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GooseFSxClientClusterId")]
        public string GooseFSxClientClusterId{ get; set; }

        /// <summary>
        /// <p>是否只读</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReadOnly")]
        public bool? ReadOnly{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "MappingPath", this.MappingPath);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamObj(map, prefix + "PublicDataSource.", this.PublicDataSource);
            this.SetParamObj(map, prefix + "GooseFSx.", this.GooseFSx);
            this.SetParamObj(map, prefix + "PublicDataset.", this.PublicDataset);
            this.SetParamObj(map, prefix + "CosPathInfo.", this.CosPathInfo);
            this.SetParamObj(map, prefix + "GooseFSSource.", this.GooseFSSource);
            this.SetParamSimple(map, prefix + "GooseFSxClientClusterId", this.GooseFSxClientClusterId);
            this.SetParamSimple(map, prefix + "ReadOnly", this.ReadOnly);
        }
    }
}

