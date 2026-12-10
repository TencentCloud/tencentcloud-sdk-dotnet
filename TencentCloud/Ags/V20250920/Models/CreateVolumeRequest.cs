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

    public class CreateVolumeRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>数据卷名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VolumeName")]
        public string VolumeName{ get; set; }

        /// <summary>
        /// <p>访问模式：ReadWriteOnce、ReadWriteMany 或 ReadOnlyMany</p><p>枚举值：</p><ul><li>ReadWriteOnce： 单实例独占读写</li><li>ReadWriteMany： 多实例共享读写</li><li>ReadOnlyMany： 多实例共享只读</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessMode")]
        public string AccessMode{ get; set; }

        /// <summary>
        /// <p>存储类型，例如 Cos、Cfs、AgentBucket；StorageSpec 或 Storage 中对应类型的字段必须与该值一致；Volume 必填，模板派生 Volume 从 VolumeTemplate 继承</p><p>枚举值：</p><ul><li>Cos： 使用 Cos 作为 Volume 存储后端</li><li>Cfs： 使用 Cfs 作为存储后端</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageType")]
        public string StorageType{ get; set; }

        /// <summary>
        /// <p>Volume 的真实存储信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Storage")]
        public Storage Storage{ get; set; }

        /// <summary>
        /// <p>标签</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public Tag[] Tags{ get; set; }

        /// <summary>
        /// <p>幂等 Token，最长 64 字符</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClientToken")]
        public string ClientToken{ get; set; }

        /// <summary>
        /// <p>访问底层存储使用的角色 ARN （暂未使用，目前使用沙箱工具的角色ARN）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageRoleArn")]
        public string StorageRoleArn{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "VolumeName", this.VolumeName);
            this.SetParamSimple(map, prefix + "AccessMode", this.AccessMode);
            this.SetParamSimple(map, prefix + "StorageType", this.StorageType);
            this.SetParamObj(map, prefix + "Storage.", this.Storage);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "ClientToken", this.ClientToken);
            this.SetParamSimple(map, prefix + "StorageRoleArn", this.StorageRoleArn);
        }
    }
}

