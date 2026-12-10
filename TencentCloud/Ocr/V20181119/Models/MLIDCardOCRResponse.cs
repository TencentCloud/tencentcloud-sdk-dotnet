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

namespace TencentCloud.Ocr.V20181119.Models
{
    using System.Collections.Generic;

    public class MLIDCardOCRResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 身份证号
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ID")]
        public string ID{ get; set; }

        /// <summary>
        /// 姓名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 地址
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Address")]
        public string Address{ get; set; }

        /// <summary>
        /// 性别
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sex")]
        public string Sex{ get; set; }

        /// <summary>
        /// 该字段已废弃， 将固定返回空数组，不建议使用。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Warn")]
        [System.Obsolete]
        public long?[] Warn{ get; set; }

        /// <summary>
        /// 证件图片
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Image")]
        public string Image{ get; set; }

        /// <summary>
        /// 该字段已废弃， 将固定返回"1"，不建议使用。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdvancedInfo")]
        [System.Obsolete]
        public string AdvancedInfo{ get; set; }

        /// <summary>
        /// 证件类型
        /// MyKad  身份证
        /// MyPR    永居证
        /// MyTentera   军官证
        /// MyKAS    临时身份证
        /// POLIS  警察证
        /// IKAD   劳工证
        /// MyKid 儿童卡
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// 出生日期（目前该字段仅支持IKAD劳工证、MyKad 身份证）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Birthday")]
        public string Birthday{ get; set; }

        /// <summary>
        /// 马来身份证背面号码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MyKadNumber")]
        public string MyKadNumber{ get; set; }

        /// <summary>
        /// 告警码
        /// -9101 证件边框不完整告警
        /// -9102 证件复印件告警
        /// -9103 证件翻拍告警
        /// -9104 证件PS告警
        /// -9107 证件反光告警
        /// -9108 证件模糊告警
        /// -9109 告警能力未开通
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WarnCardInfos")]
        public long?[] WarnCardInfos{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ID", this.ID);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Address", this.Address);
            this.SetParamSimple(map, prefix + "Sex", this.Sex);
            this.SetParamArraySimple(map, prefix + "Warn.", this.Warn);
            this.SetParamSimple(map, prefix + "Image", this.Image);
            this.SetParamSimple(map, prefix + "AdvancedInfo", this.AdvancedInfo);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "Birthday", this.Birthday);
            this.SetParamSimple(map, prefix + "MyKadNumber", this.MyKadNumber);
            this.SetParamArraySimple(map, prefix + "WarnCardInfos.", this.WarnCardInfos);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

