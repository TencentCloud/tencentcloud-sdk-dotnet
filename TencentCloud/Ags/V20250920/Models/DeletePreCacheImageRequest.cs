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

    public class DeletePreCacheImageRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>镜像地址</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Image")]
        public string Image{ get; set; }

        /// <summary>
        /// <p>镜像摘要。按镜像参数定位时，请使用创建预热任务返回的 ImageDigest。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageDigest")]
        public string ImageDigest{ get; set; }

        /// <summary>
        /// <p>镜像仓库类型：<code>enterprise</code>、<code>personal</code>、<code>custom</code> 。</p><p>枚举值：</p><ul><li>enterprise： tcr 企业容器镜像服务</li><li>personal： ccr 个人容器镜像服务</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageRegistryType")]
        public string ImageRegistryType{ get; set; }

        /// <summary>
        /// <p>预热资源 ID。普通镜像以 pcimg- 开头，镜像卷以 pcvol- 开头。</p><p>按 ID 卸载镜像卷须同时指定 PreCacheType 为 image_volume。也可改用 Image、ImageDigest 和 ImageRegistryType 三个参数定位，两种方式互斥。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PreCacheImageId")]
        public string PreCacheImageId{ get; set; }

        /// <summary>
        /// <p>预热资源类型</p><p>枚举值：</p><ul><li>image： 普通镜像</li><li>image_volume： 镜像卷</li></ul><p>默认值：image</p><p>卸载镜像卷时请指定 image_volume。仅卸载当前账号的预热记录，保留底层镜像卷，资源被引用时不能卸载。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PreCacheType")]
        public string PreCacheType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Image", this.Image);
            this.SetParamSimple(map, prefix + "ImageDigest", this.ImageDigest);
            this.SetParamSimple(map, prefix + "ImageRegistryType", this.ImageRegistryType);
            this.SetParamSimple(map, prefix + "PreCacheImageId", this.PreCacheImageId);
            this.SetParamSimple(map, prefix + "PreCacheType", this.PreCacheType);
        }
    }
}

