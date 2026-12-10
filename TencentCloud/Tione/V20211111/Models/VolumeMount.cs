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

    public class VolumeMount : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>cfs的配置信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CFSConfig")]
        public CFSConfig CFSConfig{ get; set; }

        /// <summary>
        /// <p>挂载源类型，CFS、COS、PUBLIC_DATA_SOURCE，默认为CFS</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VolumeSourceType")]
        public string VolumeSourceType{ get; set; }

        /// <summary>
        /// <p>自定义容器内挂载路径</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MountPath")]
        public string MountPath{ get; set; }

        /// <summary>
        /// <p>挂载数据源时的配置信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublicDataSource")]
        public PublicDataSourceFS PublicDataSource{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "CFSConfig.", this.CFSConfig);
            this.SetParamSimple(map, prefix + "VolumeSourceType", this.VolumeSourceType);
            this.SetParamSimple(map, prefix + "MountPath", this.MountPath);
            this.SetParamObj(map, prefix + "PublicDataSource.", this.PublicDataSource);
        }
    }
}

