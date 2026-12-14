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

    public class ImageCache : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>镜像缓存Id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageCacheId")]
        public string ImageCacheId{ get; set; }

        /// <summary>
        /// <p>镜像缓存名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageCacheName")]
        public string ImageCacheName{ get; set; }

        /// <summary>
        /// <p>镜像缓存大小。单位：GiB</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageCacheSize")]
        public ulong? ImageCacheSize{ get; set; }

        /// <summary>
        /// <p>镜像缓存包含的镜像列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Images")]
        public string[] Images{ get; set; }

        /// <summary>
        /// <p>创建时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreationTime")]
        public string CreationTime{ get; set; }

        /// <summary>
        /// <p>到期时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpireDateTime")]
        public string ExpireDateTime{ get; set; }

        /// <summary>
        /// <p>镜像缓存事件信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Events")]
        public ImageCacheEvent[] Events{ get; set; }

        /// <summary>
        /// <p>最新一次匹配到镜像缓存的时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastMatchedTime")]
        public string LastMatchedTime{ get; set; }

        /// <summary>
        /// <p>镜像缓存对应的快照Id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SnapshotId")]
        public string SnapshotId{ get; set; }

        /// <summary>
        /// <p>镜像缓存状态，可能取值：<br>Pending：创建中<br>Ready：创建完成<br>Failed：创建失败<br>Updating：更新中<br>UpdateFailed：更新失败<br>只有状态为Ready时，才能正常使用镜像缓存</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>镜像缓存保留时间天数，过期将会自动清理，默认为0，永不过期。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RetentionDays")]
        public ulong? RetentionDays{ get; set; }

        /// <summary>
        /// <p>镜像拉取凭证</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageRegistryCredentials")]
        public ImageRegistryCredential[] ImageRegistryCredentials{ get; set; }

        /// <summary>
        /// <p>腾讯云标签</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public Tag[] Tags{ get; set; }

        /// <summary>
        /// <p>镜像缓存类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageCacheType")]
        public string ImageCacheType{ get; set; }

        /// <summary>
        /// <p>镜像缓存所属snapshotter类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Snapshotter")]
        public string Snapshotter{ get; set; }

        /// <summary>
        /// <p>镜像缓存盘的动态容量区间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageCacheSizeRange")]
        public ImageCacheSizeRange ImageCacheSizeRange{ get; set; }

        /// <summary>
        /// <p>SnapshotId 对应的源盘容量</p><p>单位：GiB</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SnapshotDiskSize")]
        public ulong? SnapshotDiskSize{ get; set; }

        /// <summary>
        /// <p>SnapshotId 对应的快照实际占用量</p><p>单位：MiB</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SnapshotUsedSizeMiB")]
        public ulong? SnapshotUsedSizeMiB{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ImageCacheId", this.ImageCacheId);
            this.SetParamSimple(map, prefix + "ImageCacheName", this.ImageCacheName);
            this.SetParamSimple(map, prefix + "ImageCacheSize", this.ImageCacheSize);
            this.SetParamArraySimple(map, prefix + "Images.", this.Images);
            this.SetParamSimple(map, prefix + "CreationTime", this.CreationTime);
            this.SetParamSimple(map, prefix + "ExpireDateTime", this.ExpireDateTime);
            this.SetParamArrayObj(map, prefix + "Events.", this.Events);
            this.SetParamSimple(map, prefix + "LastMatchedTime", this.LastMatchedTime);
            this.SetParamSimple(map, prefix + "SnapshotId", this.SnapshotId);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "RetentionDays", this.RetentionDays);
            this.SetParamArrayObj(map, prefix + "ImageRegistryCredentials.", this.ImageRegistryCredentials);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "ImageCacheType", this.ImageCacheType);
            this.SetParamSimple(map, prefix + "Snapshotter", this.Snapshotter);
            this.SetParamObj(map, prefix + "ImageCacheSizeRange.", this.ImageCacheSizeRange);
            this.SetParamSimple(map, prefix + "SnapshotDiskSize", this.SnapshotDiskSize);
            this.SetParamSimple(map, prefix + "SnapshotUsedSizeMiB", this.SnapshotUsedSizeMiB);
        }
    }
}

