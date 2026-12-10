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

namespace TencentCloud.Cfs.V20190719.Models
{
    using System.Collections.Generic;

    public class CreateMigrationTaskRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>迁移任务名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskName")]
        public string TaskName{ get; set; }

        /// <summary>
        /// <p>迁移方式标志位，默认为0。0：桶迁移；1：清单迁移</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MigrationType")]
        public ulong? MigrationType{ get; set; }

        /// <summary>
        /// <p>迁移模式，默认为0。0: 全量迁移</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MigrationMode")]
        public ulong? MigrationMode{ get; set; }

        /// <summary>
        /// <p>数据源账号的 SecretId</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SrcSecretId")]
        public string SrcSecretId{ get; set; }

        /// <summary>
        /// <p>数据源账号的 SecretKey</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SrcSecretKey")]
        public string SrcSecretKey{ get; set; }

        /// <summary>
        /// <p>文件系统实例 ID，通过查询文件系统 <a href="https://cloud.tencent.com/document/product/582/38170">DescribeCfsFileSystems</a> 获取</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileSystemId")]
        public string FileSystemId{ get; set; }

        /// <summary>
        /// <p>文件系统内目录路径，不涉及实际挂载子目录/根目录，无需以/cfs/作为前缀</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FsPath")]
        public string FsPath{ get; set; }

        /// <summary>
        /// <p>同名文件迁移时覆盖策略，默认为0。0: 最后修改时间优先；1: 全覆盖；2: 不覆盖</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CoverType")]
        public ulong? CoverType{ get; set; }

        /// <summary>
        /// <p>数据源服务商</p><p>枚举值：</p><ul><li>COS： 腾讯云COS</li><li>OSS： 阿里云OSS</li><li>OBS： 华为云OBS</li><li>BOS： 百度云BOS</li><li>TOS： 火山引擎TOS</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SrcService")]
        public string SrcService{ get; set; }

        /// <summary>
        /// <p>数据源桶名称；桶迁移时，BucketName 和 BucketAddress 必填其一，清单迁移时无需填写此参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BucketName")]
        public string BucketName{ get; set; }

        /// <summary>
        /// <p>数据源桶地域</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BucketRegion")]
        public string BucketRegion{ get; set; }

        /// <summary>
        /// <p>数据源桶地址；桶迁移时，BucketName 和 BucketAddress 必填其一，清单迁移时无需填写此参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BucketAddress")]
        public string BucketAddress{ get; set; }

        /// <summary>
        /// <p>清单地址，迁移方式为清单迁移时必填</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ListAddress")]
        public string ListAddress{ get; set; }

        /// <summary>
        /// <p>目标文件系统名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FsName")]
        public string FsName{ get; set; }

        /// <summary>
        /// <p>源桶路径，默认为 /</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BucketPath")]
        public string BucketPath{ get; set; }

        /// <summary>
        /// <p>迁移方向；0：对象存储迁移至文件系统，1：文件系统迁移至对象存储。默认为0</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Direction")]
        public ulong? Direction{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TaskName", this.TaskName);
            this.SetParamSimple(map, prefix + "MigrationType", this.MigrationType);
            this.SetParamSimple(map, prefix + "MigrationMode", this.MigrationMode);
            this.SetParamSimple(map, prefix + "SrcSecretId", this.SrcSecretId);
            this.SetParamSimple(map, prefix + "SrcSecretKey", this.SrcSecretKey);
            this.SetParamSimple(map, prefix + "FileSystemId", this.FileSystemId);
            this.SetParamSimple(map, prefix + "FsPath", this.FsPath);
            this.SetParamSimple(map, prefix + "CoverType", this.CoverType);
            this.SetParamSimple(map, prefix + "SrcService", this.SrcService);
            this.SetParamSimple(map, prefix + "BucketName", this.BucketName);
            this.SetParamSimple(map, prefix + "BucketRegion", this.BucketRegion);
            this.SetParamSimple(map, prefix + "BucketAddress", this.BucketAddress);
            this.SetParamSimple(map, prefix + "ListAddress", this.ListAddress);
            this.SetParamSimple(map, prefix + "FsName", this.FsName);
            this.SetParamSimple(map, prefix + "BucketPath", this.BucketPath);
            this.SetParamSimple(map, prefix + "Direction", this.Direction);
        }
    }
}

