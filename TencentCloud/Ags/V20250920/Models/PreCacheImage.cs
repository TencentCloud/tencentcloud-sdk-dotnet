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

    public class PreCacheImage : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>镜像地址</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Image")]
        public string Image{ get; set; }

        /// <summary>
        /// <p>镜像 Digest</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageDigest")]
        public string ImageDigest{ get; set; }

        /// <summary>
        /// <p>镜像仓库类型：<code>enterprise</code>、<code>personal</code>、<code>custom</code> 。</p><p>枚举值：</p><ul><li>enterprise： tcr 企业容器镜像服务</li><li>personal： ccr 个人容器镜像服务</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageRegistryType")]
        public string ImageRegistryType{ get; set; }

        /// <summary>
        /// <p>镜像预热状态</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>镜像预热创建时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>镜像预热ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PreCacheImageId")]
        public string PreCacheImageId{ get; set; }

        /// <summary>
        /// <p>镜像预热来源</p><p>枚举值：</p><ul><li>AUTO： Sandbox Tool / Instance 自动预热</li><li>EXPLICIT： 手动预热</li><li>TCR_AUTO： TCR自动预热</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceType")]
        public string SourceType{ get; set; }

        /// <summary>
        /// <p>镜像预热存储大小</p><p>单位：Byte</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CachedImageSizeBytes")]
        public long? CachedImageSizeBytes{ get; set; }

        /// <summary>
        /// <p>镜像预热完成时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReadyTime")]
        public string ReadyTime{ get; set; }

        /// <summary>
        /// <p>该预热镜像最近一次被沙箱实例使用时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastUsedTime")]
        public string LastUsedTime{ get; set; }

        /// <summary>
        /// <p>镜像预热闲置过期清理配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IdleTTL")]
        public string IdleTTL{ get; set; }

        /// <summary>
        /// <p>预计镜像预热过期清理时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpireTime")]
        public string ExpireTime{ get; set; }

        /// <summary>
        /// <p>镜像仓库ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PreCacheImageRepositoryId")]
        public string PreCacheImageRepositoryId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Image", this.Image);
            this.SetParamSimple(map, prefix + "ImageDigest", this.ImageDigest);
            this.SetParamSimple(map, prefix + "ImageRegistryType", this.ImageRegistryType);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "PreCacheImageId", this.PreCacheImageId);
            this.SetParamSimple(map, prefix + "SourceType", this.SourceType);
            this.SetParamSimple(map, prefix + "CachedImageSizeBytes", this.CachedImageSizeBytes);
            this.SetParamSimple(map, prefix + "ReadyTime", this.ReadyTime);
            this.SetParamSimple(map, prefix + "LastUsedTime", this.LastUsedTime);
            this.SetParamSimple(map, prefix + "IdleTTL", this.IdleTTL);
            this.SetParamSimple(map, prefix + "ExpireTime", this.ExpireTime);
            this.SetParamSimple(map, prefix + "PreCacheImageRepositoryId", this.PreCacheImageRepositoryId);
        }
    }
}

