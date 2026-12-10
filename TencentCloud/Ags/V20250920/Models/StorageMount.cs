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

namespace TencentCloud.Ags.V20250920.Models
{
    using System.Collections.Generic;

    public class StorageMount : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>存储挂载配置名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>存储配置</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageSource")]
        public StorageSource StorageSource{ get; set; }

        /// <summary>
        /// <p>沙箱实例本地挂载路径</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MountPath")]
        public string MountPath{ get; set; }

        /// <summary>
        /// <p>存储挂载读写权限配置，默认为false</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReadOnly")]
        public bool? ReadOnly{ get; set; }

        /// <summary>
        /// <p>Volume的引用</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Volume")]
        public VolumeRef Volume{ get; set; }

        /// <summary>
        /// <p>VolumeTemplate 的引用以及派生规则</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VolumeTemplate")]
        public VolumeTemplateRef VolumeTemplate{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamObj(map, prefix + "StorageSource.", this.StorageSource);
            this.SetParamSimple(map, prefix + "MountPath", this.MountPath);
            this.SetParamSimple(map, prefix + "ReadOnly", this.ReadOnly);
            this.SetParamObj(map, prefix + "Volume.", this.Volume);
            this.SetParamObj(map, prefix + "VolumeTemplate.", this.VolumeTemplate);
        }
    }
}

