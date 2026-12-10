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

    public class ImageTag : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 仓库名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RepoName")]
        public string RepoName{ get; set; }

        /// <summary>
        /// 版本名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagName")]
        public string TagName{ get; set; }

        /// <summary>
        /// 版本ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagId")]
        public string TagId{ get; set; }

        /// <summary>
        /// 镜像ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageId")]
        public string ImageId{ get; set; }

        /// <summary>
        /// 大小
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Size")]
        public string Size{ get; set; }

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
        /// 镜像制作者
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Author")]
        public string Author{ get; set; }

        /// <summary>
        /// CPU架构
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Architecture")]
        public string Architecture{ get; set; }

        /// <summary>
        /// Docker客户端版本
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DockerVersion")]
        public string DockerVersion{ get; set; }

        /// <summary>
        /// 操作系统
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Os")]
        public string Os{ get; set; }

        /// <summary>
        /// push时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PushTime")]
        public string PushTime{ get; set; }

        /// <summary>
        /// 单位为字节
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SizeByte")]
        public long? SizeByte{ get; set; }

        /// <summary>
        /// TcrRepoInfo值
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TcrRepoInfo")]
        public TcrRepoInfo TcrRepoInfo{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RepoName", this.RepoName);
            this.SetParamSimple(map, prefix + "TagName", this.TagName);
            this.SetParamSimple(map, prefix + "TagId", this.TagId);
            this.SetParamSimple(map, prefix + "ImageId", this.ImageId);
            this.SetParamSimple(map, prefix + "Size", this.Size);
            this.SetParamSimple(map, prefix + "CreationTime", this.CreationTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "Author", this.Author);
            this.SetParamSimple(map, prefix + "Architecture", this.Architecture);
            this.SetParamSimple(map, prefix + "DockerVersion", this.DockerVersion);
            this.SetParamSimple(map, prefix + "Os", this.Os);
            this.SetParamSimple(map, prefix + "PushTime", this.PushTime);
            this.SetParamSimple(map, prefix + "SizeByte", this.SizeByte);
            this.SetParamObj(map, prefix + "TcrRepoInfo.", this.TcrRepoInfo);
        }
    }
}

