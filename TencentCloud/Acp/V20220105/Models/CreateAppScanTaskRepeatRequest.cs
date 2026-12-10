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

namespace TencentCloud.Acp.V20220105.Models
{
    using System.Collections.Generic;

    public class CreateAppScanTaskRepeatRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 任务来源, 0:小程序诊断, 1:预留字段(暂未使用), 2:app诊断(android), 3:app漏洞扫描;
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Source")]
        public long? Source{ get; set; }

        /// <summary>
        /// 应用平台, 0:android, 1:ios, 2:小程序
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Platform")]
        public long? Platform{ get; set; }

        /// <summary>
        /// 任务类型, 0:基础版, 1:专家版, 2:本地化
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskType")]
        public long? TaskType{ get; set; }

        /// <summary>
        /// 原诊断任务ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrgTaskID")]
        public string OrgTaskID{ get; set; }

        /// <summary>
        /// App包名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppPackage")]
        public string AppPackage{ get; set; }

        /// <summary>
        /// 上传的文件ID(任务来源为1时必填)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileID")]
        public string FileID{ get; set; }

        /// <summary>
        /// 软件下载链接地址(任务来源为2时必填)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppDownloadUrl")]
        public string AppDownloadUrl{ get; set; }

        /// <summary>
        /// 隐私文本下载地址(任务来源为2时必填)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrivacyTextUrl")]
        public string PrivacyTextUrl{ get; set; }

        /// <summary>
        /// 应用名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppName")]
        public string AppName{ get; set; }

        /// <summary>
        /// 隐私申明文件名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrivacyTextName")]
        public string PrivacyTextName{ get; set; }

        /// <summary>
        /// 软件Sha1值(PrivacyTextMD5不为空时必填)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppSha1")]
        public string AppSha1{ get; set; }

        /// <summary>
        /// 隐私申明文本md5(AppSha1不为空时必填)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrivacyTextMD5")]
        public string PrivacyTextMD5{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Source", this.Source);
            this.SetParamSimple(map, prefix + "Platform", this.Platform);
            this.SetParamSimple(map, prefix + "TaskType", this.TaskType);
            this.SetParamSimple(map, prefix + "OrgTaskID", this.OrgTaskID);
            this.SetParamSimple(map, prefix + "AppPackage", this.AppPackage);
            this.SetParamSimple(map, prefix + "FileID", this.FileID);
            this.SetParamSimple(map, prefix + "AppDownloadUrl", this.AppDownloadUrl);
            this.SetParamSimple(map, prefix + "PrivacyTextUrl", this.PrivacyTextUrl);
            this.SetParamSimple(map, prefix + "AppName", this.AppName);
            this.SetParamSimple(map, prefix + "PrivacyTextName", this.PrivacyTextName);
            this.SetParamSimple(map, prefix + "AppSha1", this.AppSha1);
            this.SetParamSimple(map, prefix + "PrivacyTextMD5", this.PrivacyTextMD5);
        }
    }
}

