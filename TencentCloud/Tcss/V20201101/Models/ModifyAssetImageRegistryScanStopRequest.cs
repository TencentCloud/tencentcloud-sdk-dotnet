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

namespace TencentCloud.Tcss.V20201101.Models
{
    using System.Collections.Generic;

    public class ModifyAssetImageRegistryScanStopRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 是否扫描全部镜像
        /// </summary>
        [Newtonsoft.Json.JsonProperty("All")]
        public bool? All{ get; set; }

        /// <summary>
        /// 扫描的镜像列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Images")]
        public ImageInfo[] Images{ get; set; }

        /// <summary>
        /// 扫描的镜像列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public ulong?[] Id{ get; set; }

        /// <summary>
        /// 过滤条件
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filters")]
        public AssetFilters[] Filters{ get; set; }

        /// <summary>
        /// 不要扫描的镜像列表，与Filters配合使用
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExcludeImageList")]
        public ulong?[] ExcludeImageList{ get; set; }

        /// <summary>
        /// 是否仅扫描各repository最新版本的镜像
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OnlyScanLatest")]
        public bool? OnlyScanLatest{ get; set; }

        /// <summary>
        /// 停止的任务ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskID")]
        public ulong? TaskID{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "All", this.All);
            this.SetParamArrayObj(map, prefix + "Images.", this.Images);
            this.SetParamArraySimple(map, prefix + "Id.", this.Id);
            this.SetParamArrayObj(map, prefix + "Filters.", this.Filters);
            this.SetParamArraySimple(map, prefix + "ExcludeImageList.", this.ExcludeImageList);
            this.SetParamSimple(map, prefix + "OnlyScanLatest", this.OnlyScanLatest);
            this.SetParamSimple(map, prefix + "TaskID", this.TaskID);
        }
    }
}

