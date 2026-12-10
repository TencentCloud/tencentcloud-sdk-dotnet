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

namespace TencentCloud.Tcr.V20190924.Models
{
    using System.Collections.Generic;

    public class Favors : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 仓库名字
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RepoName")]
        public string RepoName{ get; set; }

        /// <summary>
        /// 仓库类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RepoType")]
        public string RepoType{ get; set; }

        /// <summary>
        /// Pull总共的次数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PullCount")]
        public long? PullCount{ get; set; }

        /// <summary>
        /// 仓库收藏次数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FavorCount")]
        public long? FavorCount{ get; set; }

        /// <summary>
        /// 仓库是否公开
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Public")]
        public long? Public{ get; set; }

        /// <summary>
        /// 是否为官方所有
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsQcloudOfficial")]
        public bool? IsQcloudOfficial{ get; set; }

        /// <summary>
        /// 仓库Tag的数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagCount")]
        public long? TagCount{ get; set; }

        /// <summary>
        /// Logo
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Logo")]
        public string Logo{ get; set; }

        /// <summary>
        /// 地域
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// 地域的Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegionId")]
        public long? RegionId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RepoName", this.RepoName);
            this.SetParamSimple(map, prefix + "RepoType", this.RepoType);
            this.SetParamSimple(map, prefix + "PullCount", this.PullCount);
            this.SetParamSimple(map, prefix + "FavorCount", this.FavorCount);
            this.SetParamSimple(map, prefix + "Public", this.Public);
            this.SetParamSimple(map, prefix + "IsQcloudOfficial", this.IsQcloudOfficial);
            this.SetParamSimple(map, prefix + "TagCount", this.TagCount);
            this.SetParamSimple(map, prefix + "Logo", this.Logo);
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "RegionId", this.RegionId);
        }
    }
}

