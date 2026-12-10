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

namespace TencentCloud.Ess.V20201111.Models
{
    using System.Collections.Generic;

    public class CreatePreparedPersonalEsignRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>个人用户姓名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserName")]
        public string UserName{ get; set; }

        /// <summary>
        /// <p>证件号码，应符合以下规则</p><ul><li> 中国大陆居民身份证号码应为18位字符串，由数字和大写字母X组成（如存在X，请大写）。</li><li>中国港澳居民来往内地通行证号码共11位。第1位为字母，“H”字头签发给中国香港居民，“M”字头签发给中国澳门居民；第2位至第11位为数字。。</li><li>中国港澳台居民居住证号码编码规则与中国大陆身份证相同，应为18位字符串。</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IdCardNumber")]
        public string IdCardNumber{ get; set; }

        /// <summary>
        /// <p>印章名称，长度1-50个字。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SealName")]
        public string SealName{ get; set; }

        /// <summary>
        /// <p>代理企业和员工的信息。<br>在集团企业代理子企业操作的场景中，需设置此参数。在此情境下，ProxyOrganizationId（子企业的组织ID）为必填项。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Agent")]
        public Agent Agent{ get; set; }

        /// <summary>
        /// <p>执行本接口操作的员工信息。<br>注: <code>在调用此接口时，请确保指定的员工已获得所需的接口调用权限，并具备接口传入的相应资源的数据权限。</code></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Operator")]
        public UserInfo Operator{ get; set; }

        /// <summary>
        /// <p>证件类型，支持以下类型</p><ul><li>ID_CARD : 中国大陆居民身份证 (默认值)</li><li>HONGKONG_AND_MACAO : 中国港澳居民来往内地通行证</li><li>HONGKONG_MACAO_AND_TAIWAN : 中国港澳台居民居住证(格式同 中国大陆居民身份证)</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IdCardType")]
        public string IdCardType{ get; set; }

        /// <summary>
        /// <p>手机号码；当需要开通“授权签”时，该参数必传</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Mobile")]
        public string Mobile{ get; set; }

        /// <summary>
        /// <p>印章图片文件 id<br>取值：<br>填写的FileId通过UploadFiles接口上传文件获取。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileId")]
        public string FileId{ get; set; }

        /// <summary>
        /// <p>印章颜色（参数ProcessSeal=true时生效）<br>默认值：BLACK黑色<br>取值:<br>BLACK 黑色,<br>RED 红色,<br>BLUE 蓝色。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SealColor")]
        public string SealColor{ get; set; }

        /// <summary>
        /// <p>是否处理印章，默认不做印章处理。<br>取值如下：</p><ul><li>false：不做任何处理；</li><li>true：做透明化处理和颜色增强。</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProcessSeal")]
        public bool? ProcessSeal{ get; set; }

        /// <summary>
        /// <p>“授权签”使用的场景值, 可以选择的场景值如下:<ul><li> <strong>E_PRESCRIPTION_AUTO_SIGN</strong> :  电子处方场景</li><li> <strong>OTHER</strong> :  通用场景</li></ul>注: <code>不传默认为处方单场景，即E_PRESCRIPTION_AUTO_SIGN</code></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SceneKey")]
        public string SceneKey{ get; set; }

        /// <summary>
        /// <p>该字段已不再使用，设置不生效。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LicenseType")]
        [System.Obsolete]
        public long? LicenseType{ get; set; }

        /// <summary>
        /// <p>该字段已不再使用，请使用 FileId 参数代替。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SealImage")]
        [System.Obsolete]
        public string SealImage{ get; set; }

        /// <summary>
        /// <p>该字段已不再使用，设置不生效。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableAutoSign")]
        [System.Obsolete]
        public bool? EnableAutoSign{ get; set; }

        /// <summary>
        /// <p>该字段已不再使用，设置不生效。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SealImageCompress")]
        [System.Obsolete]
        public bool? SealImageCompress{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "UserName", this.UserName);
            this.SetParamSimple(map, prefix + "IdCardNumber", this.IdCardNumber);
            this.SetParamSimple(map, prefix + "SealName", this.SealName);
            this.SetParamObj(map, prefix + "Agent.", this.Agent);
            this.SetParamObj(map, prefix + "Operator.", this.Operator);
            this.SetParamSimple(map, prefix + "IdCardType", this.IdCardType);
            this.SetParamSimple(map, prefix + "Mobile", this.Mobile);
            this.SetParamSimple(map, prefix + "FileId", this.FileId);
            this.SetParamSimple(map, prefix + "SealColor", this.SealColor);
            this.SetParamSimple(map, prefix + "ProcessSeal", this.ProcessSeal);
            this.SetParamSimple(map, prefix + "SceneKey", this.SceneKey);
            this.SetParamSimple(map, prefix + "LicenseType", this.LicenseType);
            this.SetParamSimple(map, prefix + "SealImage", this.SealImage);
            this.SetParamSimple(map, prefix + "EnableAutoSign", this.EnableAutoSign);
            this.SetParamSimple(map, prefix + "SealImageCompress", this.SealImageCompress);
        }
    }
}

