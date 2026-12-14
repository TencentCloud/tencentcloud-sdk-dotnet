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

    public class UpdateImageCacheRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>镜像缓存ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageCacheId")]
        public string ImageCacheId{ get; set; }

        /// <summary>
        /// <p>镜像缓存名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageCacheName")]
        public string ImageCacheName{ get; set; }

        /// <summary>
        /// <p>镜像仓库凭证数组</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageRegistryCredentials")]
        public ImageRegistryCredential[] ImageRegistryCredentials{ get; set; }

        /// <summary>
        /// <p>用于制作镜像缓存的容器镜像列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Images")]
        public string[] Images{ get; set; }

        /// <summary>
        /// <p>镜像缓存的大小。默认为20 GiB。取值范围参考<a href="https://cloud.tencent.com/document/product/362/2353">云硬盘类型</a>中的高性能云盘类型的大小限制。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageCacheSize")]
        public ulong? ImageCacheSize{ get; set; }

        /// <summary>
        /// <p>镜像缓存保留时间天数，过期将会自动清理，默认为0，永不过期。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RetentionDays")]
        public ulong? RetentionDays{ get; set; }

        /// <summary>
        /// <p>安全组Id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecurityGroupIds")]
        public string[] SecurityGroupIds{ get; set; }

        /// <summary>
        /// <p>腾讯云标签</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public Tag[] Tags{ get; set; }

        /// <summary>
        /// <p>镜像缓存盘的动态容量区间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageCacheSizeRange")]
        public ImageCacheSizeRange ImageCacheSizeRange{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ImageCacheId", this.ImageCacheId);
            this.SetParamSimple(map, prefix + "ImageCacheName", this.ImageCacheName);
            this.SetParamArrayObj(map, prefix + "ImageRegistryCredentials.", this.ImageRegistryCredentials);
            this.SetParamArraySimple(map, prefix + "Images.", this.Images);
            this.SetParamSimple(map, prefix + "ImageCacheSize", this.ImageCacheSize);
            this.SetParamSimple(map, prefix + "RetentionDays", this.RetentionDays);
            this.SetParamArraySimple(map, prefix + "SecurityGroupIds.", this.SecurityGroupIds);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamObj(map, prefix + "ImageCacheSizeRange.", this.ImageCacheSizeRange);
        }
    }
}

