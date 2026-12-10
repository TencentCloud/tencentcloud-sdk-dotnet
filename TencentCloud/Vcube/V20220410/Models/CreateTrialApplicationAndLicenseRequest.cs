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

namespace TencentCloud.Vcube.V20220410.Models
{
    using System.Collections.Generic;

    public class CreateTrialApplicationAndLicenseRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>应用名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppName")]
        public string AppName{ get; set; }

        /// <summary>
        /// <p>应用ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BundleId")]
        public string BundleId{ get; set; }

        /// <summary>
        /// <p>包名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PackageName")]
        public string PackageName{ get; set; }

        /// <summary>
        /// <p>鸿蒙包包名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BundleName")]
        public string BundleName{ get; set; }

        /// <summary>
        /// <p>功能 id 数组</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FeatureIds")]
        public long?[] FeatureIds{ get; set; }

        /// <summary>
        /// <p>是否要开通优图功能</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("XMagic")]
        public bool? XMagic{ get; set; }

        /// <summary>
        /// <p>营业执照</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CompanyPermit")]
        public string CompanyPermit{ get; set; }

        /// <summary>
        /// <p>公司类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CompanyType")]
        public string CompanyType{ get; set; }

        /// <summary>
        /// <p>公司名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CompanyName")]
        public string CompanyName{ get; set; }

        /// <summary>
        /// <p>要开通的测试功能名称，基础套餐只能有一个</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PlanList")]
        public string[] PlanList{ get; set; }

        /// <summary>
        /// <p>Mac 进程名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MacBundleId")]
        public string MacBundleId{ get; set; }

        /// <summary>
        /// <p>Windows 进程名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WinProcessName")]
        public string WinProcessName{ get; set; }

        /// <summary>
        /// <p>要创建到哪个平台，web、mobile、pc，默认mobile</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Platform")]
        public string Platform{ get; set; }

        /// <summary>
        /// <p>授权域名列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DomainList")]
        public string[] DomainList{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AppName", this.AppName);
            this.SetParamSimple(map, prefix + "BundleId", this.BundleId);
            this.SetParamSimple(map, prefix + "PackageName", this.PackageName);
            this.SetParamSimple(map, prefix + "BundleName", this.BundleName);
            this.SetParamArraySimple(map, prefix + "FeatureIds.", this.FeatureIds);
            this.SetParamSimple(map, prefix + "XMagic", this.XMagic);
            this.SetParamSimple(map, prefix + "CompanyPermit", this.CompanyPermit);
            this.SetParamSimple(map, prefix + "CompanyType", this.CompanyType);
            this.SetParamSimple(map, prefix + "CompanyName", this.CompanyName);
            this.SetParamArraySimple(map, prefix + "PlanList.", this.PlanList);
            this.SetParamSimple(map, prefix + "MacBundleId", this.MacBundleId);
            this.SetParamSimple(map, prefix + "WinProcessName", this.WinProcessName);
            this.SetParamSimple(map, prefix + "Platform", this.Platform);
            this.SetParamArraySimple(map, prefix + "DomainList.", this.DomainList);
        }
    }
}

