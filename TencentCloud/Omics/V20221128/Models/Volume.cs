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

namespace TencentCloud.Omics.V20221128.Models
{
    using System.Collections.Generic;

    public class Volume : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 缓存卷ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VolumeId")]
        public string VolumeId{ get; set; }

        /// <summary>
        /// 名称。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 描述。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// 环境ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnvironmentId")]
        public string EnvironmentId{ get; set; }

        /// <summary>
        /// 缓存卷类型，取值范围：
        /// * SHARED：多点挂载共享存储
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// 缓存卷规格，取值范围：
        /// 
        /// - SD：通用标准型
        /// - HP：通用性能型
        /// - TB：turbo标准型
        /// - TP：turbo性能型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Spec")]
        public string Spec{ get; set; }

        /// <summary>
        /// 缓存卷大小（GB）。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Capacity")]
        public ulong? Capacity{ get; set; }

        /// <summary>
        /// 缓存卷使用量（Byte）。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Usage")]
        public ulong? Usage{ get; set; }

        /// <summary>
        /// 缓存卷吞吐上限（MiB/s）。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BandwidthLimit")]
        public float? BandwidthLimit{ get; set; }

        /// <summary>
        /// 默认挂载路径。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefaultMountPath")]
        public string DefaultMountPath{ get; set; }

        /// <summary>
        /// 是否为默认缓存卷。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsDefault")]
        public bool? IsDefault{ get; set; }

        /// <summary>
        /// 状态。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// turbo自动扩容策略
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoScaleUpRule")]
        public VolumeAutoScaleUpRule AutoScaleUpRule{ get; set; }

        /// <summary>
        /// turbo元数据属性
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetaType")]
        public string MetaType{ get; set; }

        /// <summary>
        /// 可用区
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Zone")]
        public string Zone{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "VolumeId", this.VolumeId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "EnvironmentId", this.EnvironmentId);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "Spec", this.Spec);
            this.SetParamSimple(map, prefix + "Capacity", this.Capacity);
            this.SetParamSimple(map, prefix + "Usage", this.Usage);
            this.SetParamSimple(map, prefix + "BandwidthLimit", this.BandwidthLimit);
            this.SetParamSimple(map, prefix + "DefaultMountPath", this.DefaultMountPath);
            this.SetParamSimple(map, prefix + "IsDefault", this.IsDefault);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamObj(map, prefix + "AutoScaleUpRule.", this.AutoScaleUpRule);
            this.SetParamSimple(map, prefix + "MetaType", this.MetaType);
            this.SetParamSimple(map, prefix + "Zone", this.Zone);
        }
    }
}

