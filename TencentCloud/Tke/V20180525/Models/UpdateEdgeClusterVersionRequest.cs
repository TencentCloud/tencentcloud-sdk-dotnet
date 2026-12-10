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

namespace TencentCloud.Tke.V20180525.Models
{
    using System.Collections.Generic;

    public class UpdateEdgeClusterVersionRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 集群 Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// 需要升级到的版本
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EdgeVersion")]
        public string EdgeVersion{ get; set; }

        /// <summary>
        /// 自定义边缘组件镜像仓库前缀
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegistryPrefix")]
        public string RegistryPrefix{ get; set; }

        /// <summary>
        /// 是否跳过预检查阶段
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SkipPreCheck")]
        public bool? SkipPreCheck{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamSimple(map, prefix + "EdgeVersion", this.EdgeVersion);
            this.SetParamSimple(map, prefix + "RegistryPrefix", this.RegistryPrefix);
            this.SetParamSimple(map, prefix + "SkipPreCheck", this.SkipPreCheck);
        }
    }
}

