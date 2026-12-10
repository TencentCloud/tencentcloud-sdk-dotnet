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

namespace TencentCloud.Tsf.V20180326.Models
{
    using System.Collections.Generic;

    public class ImageRepository : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 仓库名,含命名空间,如tsf/nginx
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Reponame")]
        [System.Obsolete]
        public string Reponame{ get; set; }

        /// <summary>
        /// 仓库类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Repotype")]
        [System.Obsolete]
        public string Repotype{ get; set; }

        /// <summary>
        /// 镜像版本数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagCount")]
        public long? TagCount{ get; set; }

        /// <summary>
        /// 是否公共,1:公有,0:私有
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsPublic")]
        public long? IsPublic{ get; set; }

        /// <summary>
        /// 是否被用户收藏。true：是，false：否
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsUserFavor")]
        public bool? IsUserFavor{ get; set; }

        /// <summary>
        /// 是否是腾讯云官方仓库。 是否是腾讯云官方仓库。true：是，false：否
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsQcloudOfficial")]
        public bool? IsQcloudOfficial{ get; set; }

        /// <summary>
        /// 被所有用户收藏次数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FavorCount")]
        public long? FavorCount{ get; set; }

        /// <summary>
        /// 拉取次数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PullCount")]
        public long? PullCount{ get; set; }

        /// <summary>
        /// 描述内容
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreationTime")]
        public string CreationTime{ get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// TcrRepoInfo值
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TcrRepoInfo")]
        public TcrRepoInfo TcrRepoInfo{ get; set; }

        /// <summary>
        /// TcrBindingId值
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TcrBindingId")]
        public long? TcrBindingId{ get; set; }

        /// <summary>
        /// applicationid值
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplicationId")]
        public string ApplicationId{ get; set; }

        /// <summary>
        /// ApplicationName值（废弃）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplicationName")]
        [System.Obsolete]
        public ScalableRule ApplicationName{ get; set; }

        /// <summary>
        /// ApplicationName值
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplicationNameReal")]
        public string ApplicationNameReal{ get; set; }

        /// <summary>
        /// 是否公共,1:公有,0:私有
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Public")]
        public long? Public{ get; set; }

        /// <summary>
        /// 创建方式：manual | automatic
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateMode")]
        public string CreateMode{ get; set; }

        /// <summary>
        /// 仓库名，等同reponame字段
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RepoName")]
        public string RepoName{ get; set; }

        /// <summary>
        /// 仓库类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RepoType")]
        public string RepoType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Reponame", this.Reponame);
            this.SetParamSimple(map, prefix + "Repotype", this.Repotype);
            this.SetParamSimple(map, prefix + "TagCount", this.TagCount);
            this.SetParamSimple(map, prefix + "IsPublic", this.IsPublic);
            this.SetParamSimple(map, prefix + "IsUserFavor", this.IsUserFavor);
            this.SetParamSimple(map, prefix + "IsQcloudOfficial", this.IsQcloudOfficial);
            this.SetParamSimple(map, prefix + "FavorCount", this.FavorCount);
            this.SetParamSimple(map, prefix + "PullCount", this.PullCount);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "CreationTime", this.CreationTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamObj(map, prefix + "TcrRepoInfo.", this.TcrRepoInfo);
            this.SetParamSimple(map, prefix + "TcrBindingId", this.TcrBindingId);
            this.SetParamSimple(map, prefix + "ApplicationId", this.ApplicationId);
            this.SetParamObj(map, prefix + "ApplicationName.", this.ApplicationName);
            this.SetParamSimple(map, prefix + "ApplicationNameReal", this.ApplicationNameReal);
            this.SetParamSimple(map, prefix + "Public", this.Public);
            this.SetParamSimple(map, prefix + "CreateMode", this.CreateMode);
            this.SetParamSimple(map, prefix + "RepoName", this.RepoName);
            this.SetParamSimple(map, prefix + "RepoType", this.RepoType);
        }
    }
}

