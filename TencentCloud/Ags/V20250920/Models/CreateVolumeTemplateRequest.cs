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

    public class CreateVolumeTemplateRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>volume 模板名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VolumeTemplateName")]
        public string VolumeTemplateName{ get; set; }

        /// <summary>
        /// <p>访问模式：ReadWriteOnce、ReadWriteMany 或 ReadOnlyMany</p><p>枚举值：</p><ul><li>ReadWriteOnce： 单实例独占读写</li><li>ReadWriteMany： 多实例共享读写</li><li>ReadOnlyMany： 多实例共享只读</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessMode")]
        public string AccessMode{ get; set; }

        /// <summary>
        /// <p>回收策略：Retain 或 Delete</p><p>枚举值：</p><ul><li>Retain： 派生出的 Volume 在被沙箱使用后会保留</li><li>Delete： 派生出的 Volume 在沙箱删除后会跟随删除</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReclaimPolicy")]
        public string ReclaimPolicy{ get; set; }

        /// <summary>
        /// <p>模板存储规格；内部类型字段与 StorageType 一致</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageSpec")]
        public StorageSpec StorageSpec{ get; set; }

        /// <summary>
        /// <p>存储类型，例如 Cos、Cfs、AgentBucket、AgentCBS；StorageSpec 或 Storage 中对应类型的字段必须与该值一致</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageType")]
        public string StorageType{ get; set; }

        /// <summary>
        /// <p>派生 Volume 名称模板，可包含 ${reuse_key}</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VolumeNamePattern")]
        public string VolumeNamePattern{ get; set; }

        /// <summary>
        /// <p>预留容量字段，COS/CFS 不生效</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefaultCapacity")]
        public string DefaultCapacity{ get; set; }

        /// <summary>
        /// <p>访问底层存储使用的角色 ARN</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageRoleArn")]
        public string StorageRoleArn{ get; set; }

        /// <summary>
        /// <p>资源标签</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public Tag[] Tags{ get; set; }

        /// <summary>
        /// <p>幂等 Token，最长 64 字符</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClientToken")]
        public string ClientToken{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "VolumeTemplateName", this.VolumeTemplateName);
            this.SetParamSimple(map, prefix + "AccessMode", this.AccessMode);
            this.SetParamSimple(map, prefix + "ReclaimPolicy", this.ReclaimPolicy);
            this.SetParamObj(map, prefix + "StorageSpec.", this.StorageSpec);
            this.SetParamSimple(map, prefix + "StorageType", this.StorageType);
            this.SetParamSimple(map, prefix + "VolumeNamePattern", this.VolumeNamePattern);
            this.SetParamSimple(map, prefix + "DefaultCapacity", this.DefaultCapacity);
            this.SetParamSimple(map, prefix + "StorageRoleArn", this.StorageRoleArn);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "ClientToken", this.ClientToken);
        }
    }
}

