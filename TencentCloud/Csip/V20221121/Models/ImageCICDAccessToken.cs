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

    public class ImageCICDAccessToken : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>CI/CD Token Id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public ulong? Id{ get; set; }

        /// <summary>
        /// <p>CI/CD名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>脱敏后的CI/CD Token</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Token")]
        public string Token{ get; set; }

        /// <summary>
        /// <p>扫描结果存储时长</p><p>单位：天</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Period")]
        public ulong? Period{ get; set; }

        /// <summary>
        /// <p>已扫描镜像数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageCnt")]
        public ulong? ImageCnt{ get; set; }

        /// <summary>
        /// <p>已扫描文件数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IaCFileCnt")]
        public ulong? IaCFileCnt{ get; set; }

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
        /// <p>最近扫描状态</p><p>枚举值：</p><ul><li>NOT_SCANNED： 未扫描</li><li>SCANNING： 扫描中</li><li>SCAN_EXCEPTION： 扫描异常</li><li>FINISHED： 已扫描</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastScanStatus")]
        public string LastScanStatus{ get; set; }

        /// <summary>
        /// <p>CICD最后扫描状态</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastCICDScanStatus")]
        public string LastCICDScanStatus{ get; set; }

        /// <summary>
        /// <p>CICD最后扫描时间</p><p>参数格式：YYYY-MM-DD hh:mm:ss</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastCICDScanTime")]
        public string LastCICDScanTime{ get; set; }

        /// <summary>
        /// <p>CICD最后扫描失败原因</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CICDScanFailReason")]
        public string CICDScanFailReason{ get; set; }

        /// <summary>
        /// <p>CICD最后扫描失败解决方案</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CICDScanSolution")]
        public string CICDScanSolution{ get; set; }

        /// <summary>
        /// <p>IaC最后扫描状态</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastIaCScanStatus")]
        public string LastIaCScanStatus{ get; set; }

        /// <summary>
        /// <p>IaC最后扫描时间</p><p>参数格式：YYYY-MM-DD hh:mm:ss</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastIaCScanTime")]
        public string LastIaCScanTime{ get; set; }

        /// <summary>
        /// <p>IaC最后扫描失败原因</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IaCScanFailReason")]
        public string IaCScanFailReason{ get; set; }

        /// <summary>
        /// <p>IaC最后扫描失败解决方案</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IaCScanSolution")]
        public string IaCScanSolution{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Token", this.Token);
            this.SetParamSimple(map, prefix + "Period", this.Period);
            this.SetParamSimple(map, prefix + "ImageCnt", this.ImageCnt);
            this.SetParamSimple(map, prefix + "IaCFileCnt", this.IaCFileCnt);
            this.SetParamSimple(map, prefix + "OwnerAccountName", this.OwnerAccountName);
            this.SetParamSimple(map, prefix + "OwnerUin", this.OwnerUin);
            this.SetParamSimple(map, prefix + "OwnerAppId", this.OwnerAppId);
            this.SetParamSimple(map, prefix + "LastScanStatus", this.LastScanStatus);
            this.SetParamSimple(map, prefix + "LastCICDScanStatus", this.LastCICDScanStatus);
            this.SetParamSimple(map, prefix + "LastCICDScanTime", this.LastCICDScanTime);
            this.SetParamSimple(map, prefix + "CICDScanFailReason", this.CICDScanFailReason);
            this.SetParamSimple(map, prefix + "CICDScanSolution", this.CICDScanSolution);
            this.SetParamSimple(map, prefix + "LastIaCScanStatus", this.LastIaCScanStatus);
            this.SetParamSimple(map, prefix + "LastIaCScanTime", this.LastIaCScanTime);
            this.SetParamSimple(map, prefix + "IaCScanFailReason", this.IaCScanFailReason);
            this.SetParamSimple(map, prefix + "IaCScanSolution", this.IaCScanSolution);
        }
    }
}

