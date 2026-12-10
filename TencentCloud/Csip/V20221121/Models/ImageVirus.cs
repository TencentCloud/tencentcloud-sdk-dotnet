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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class ImageVirus : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>木马路径</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Path")]
        public string Path{ get; set; }

        /// <summary>
        /// <p>风险级别</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskLevel")]
        public string RiskLevel{ get; set; }

        /// <summary>
        /// <p>类别</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Category")]
        public string Category{ get; set; }

        /// <summary>
        /// <p>木马名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VirusName")]
        public string VirusName{ get; set; }

        /// <summary>
        /// <p>木马Tag</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public string Tags{ get; set; }

        /// <summary>
        /// <p>文件类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileType")]
        public string FileType{ get; set; }

        /// <summary>
        /// <p>文件名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileName")]
        public string FileName{ get; set; }

        /// <summary>
        /// <p>文件md5</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileMd5")]
        public string FileMd5{ get; set; }

        /// <summary>
        /// <p>文件大小</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileSize")]
        public ulong? FileSize{ get; set; }

        /// <summary>
        /// <p>首次检测时间</p><p>参数格式：YYYY-MM-DD hh:mm:ss</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FirstDetectedTime")]
        public string FirstDetectedTime{ get; set; }

        /// <summary>
        /// <p>最后检测时间</p><p>参数格式：YYYY-MM-DD hh:mm:ss</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LatestDetectedTime")]
        public string LatestDetectedTime{ get; set; }

        /// <summary>
        /// <p>镜像id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageId")]
        public string ImageId{ get; set; }

        /// <summary>
        /// <p>所属账号名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerAccountName")]
        public string OwnerAccountName{ get; set; }

        /// <summary>
        /// <p>所属账号uin</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerUin")]
        public string OwnerUin{ get; set; }

        /// <summary>
        /// <p>所属账号appid</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerAppId")]
        public ulong? OwnerAppId{ get; set; }

        /// <summary>
        /// <p>检出平台</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckPlatform")]
        public string CheckPlatform{ get; set; }

        /// <summary>
        /// <p>影响镜像数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AffectImageCount")]
        public ulong? AffectImageCount{ get; set; }

        /// <summary>
        /// <p>镜像层id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LayerId")]
        public string LayerId{ get; set; }

        /// <summary>
        /// <p>木马记录id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public ulong? Id{ get; set; }

        /// <summary>
        /// <p>木马处置建议</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Suggestion")]
        public string Suggestion{ get; set; }

        /// <summary>
        /// <p>木马描述</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>木马类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VirusType")]
        public string VirusType{ get; set; }

        /// <summary>
        /// <p>影响镜像数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AffectedImageCount")]
        public ulong? AffectedImageCount{ get; set; }

        /// <summary>
        /// <p>影响仓库镜像数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AffectedRegistryImageCount")]
        public ulong? AffectedRegistryImageCount{ get; set; }

        /// <summary>
        /// <p>影响CICD镜像数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AffectedCICDImageCount")]
        public ulong? AffectedCICDImageCount{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Path", this.Path);
            this.SetParamSimple(map, prefix + "RiskLevel", this.RiskLevel);
            this.SetParamSimple(map, prefix + "Category", this.Category);
            this.SetParamSimple(map, prefix + "VirusName", this.VirusName);
            this.SetParamSimple(map, prefix + "Tags", this.Tags);
            this.SetParamSimple(map, prefix + "FileType", this.FileType);
            this.SetParamSimple(map, prefix + "FileName", this.FileName);
            this.SetParamSimple(map, prefix + "FileMd5", this.FileMd5);
            this.SetParamSimple(map, prefix + "FileSize", this.FileSize);
            this.SetParamSimple(map, prefix + "FirstDetectedTime", this.FirstDetectedTime);
            this.SetParamSimple(map, prefix + "LatestDetectedTime", this.LatestDetectedTime);
            this.SetParamSimple(map, prefix + "ImageId", this.ImageId);
            this.SetParamSimple(map, prefix + "OwnerAccountName", this.OwnerAccountName);
            this.SetParamSimple(map, prefix + "OwnerUin", this.OwnerUin);
            this.SetParamSimple(map, prefix + "OwnerAppId", this.OwnerAppId);
            this.SetParamSimple(map, prefix + "CheckPlatform", this.CheckPlatform);
            this.SetParamSimple(map, prefix + "AffectImageCount", this.AffectImageCount);
            this.SetParamSimple(map, prefix + "LayerId", this.LayerId);
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "Suggestion", this.Suggestion);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "VirusType", this.VirusType);
            this.SetParamSimple(map, prefix + "AffectedImageCount", this.AffectedImageCount);
            this.SetParamSimple(map, prefix + "AffectedRegistryImageCount", this.AffectedRegistryImageCount);
            this.SetParamSimple(map, prefix + "AffectedCICDImageCount", this.AffectedCICDImageCount);
        }
    }
}

