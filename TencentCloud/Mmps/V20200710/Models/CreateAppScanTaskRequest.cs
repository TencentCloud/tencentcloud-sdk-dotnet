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

namespace TencentCloud.Mmps.V20200710.Models
{
    using System.Collections.Generic;

    public class CreateAppScanTaskRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 任务类型, 0:基础版, 1:专家版, 2:本地化
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskType")]
        public long? TaskType{ get; set; }

        /// <summary>
        /// 任务来源, 0:小程序诊断, 1:预留字段(暂未使用), 2:app诊断(android);
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Source")]
        public long? Source{ get; set; }

        /// <summary>
        /// 小程序AppID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppPackage")]
        public string AppPackage{ get; set; }

        /// <summary>
        /// 应用平台, 0:android, 1:ios, 2:小程序
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Platform")]
        public long? Platform{ get; set; }

        /// <summary>
        /// 小程序名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppName")]
        public string AppName{ get; set; }

        /// <summary>
        /// 小程序版本
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppVersion")]
        public string AppVersion{ get; set; }

        /// <summary>
        /// 联系人信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContactName")]
        public string ContactName{ get; set; }

        /// <summary>
        /// 联系电话
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TelNumber")]
        public string TelNumber{ get; set; }

        /// <summary>
        /// 公司名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CorpName")]
        public string CorpName{ get; set; }

        /// <summary>
        /// 商务对接人员
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SalesPerson")]
        public string SalesPerson{ get; set; }

        /// <summary>
        /// 公司邮箱
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Email")]
        public string Email{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TaskType", this.TaskType);
            this.SetParamSimple(map, prefix + "Source", this.Source);
            this.SetParamSimple(map, prefix + "AppPackage", this.AppPackage);
            this.SetParamSimple(map, prefix + "Platform", this.Platform);
            this.SetParamSimple(map, prefix + "AppName", this.AppName);
            this.SetParamSimple(map, prefix + "AppVersion", this.AppVersion);
            this.SetParamSimple(map, prefix + "ContactName", this.ContactName);
            this.SetParamSimple(map, prefix + "TelNumber", this.TelNumber);
            this.SetParamSimple(map, prefix + "CorpName", this.CorpName);
            this.SetParamSimple(map, prefix + "SalesPerson", this.SalesPerson);
            this.SetParamSimple(map, prefix + "Email", this.Email);
        }
    }
}

