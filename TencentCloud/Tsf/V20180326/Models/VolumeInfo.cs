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

namespace TencentCloud.Tsf.V20180326.Models
{
    using System.Collections.Generic;

    public class VolumeInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 数据卷类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VolumeType")]
        public string VolumeType{ get; set; }

        /// <summary>
        /// 数据卷名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VolumeName")]
        public string VolumeName{ get; set; }

        /// <summary>
        /// 数据卷配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VolumeConfig")]
        public string VolumeConfig{ get; set; }

        /// <summary>
        /// -
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConfigMapOptions")]
        public ConfigMapOption[] ConfigMapOptions{ get; set; }

        /// <summary>
        /// -
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EmptyDirOption")]
        public EmptyDirOption EmptyDirOption{ get; set; }

        /// <summary>
        /// 数据卷PVC声明模板
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VolumeClaimTemplateOption")]
        public VolumeClaimTemplatesOption VolumeClaimTemplateOption{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "VolumeType", this.VolumeType);
            this.SetParamSimple(map, prefix + "VolumeName", this.VolumeName);
            this.SetParamSimple(map, prefix + "VolumeConfig", this.VolumeConfig);
            this.SetParamArrayObj(map, prefix + "ConfigMapOptions.", this.ConfigMapOptions);
            this.SetParamObj(map, prefix + "EmptyDirOption.", this.EmptyDirOption);
            this.SetParamObj(map, prefix + "VolumeClaimTemplateOption.", this.VolumeClaimTemplateOption);
        }
    }
}

